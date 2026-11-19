#!/usr/bin/env python3
"""Compress, deduplicate, and pack WebGL build assets into Cloudflare Pages-safe (<25 MiB) chunks."""

import argparse
import concurrent.futures
import hashlib
import json
import pathlib
import shutil
import zlib

# 24.5 MiB stays 512 KiB safely below Cloudflare Pages' 25 MiB (26,214,400 byte) per-file cap
# while minimizing total HTTP chunk requests.
DEFAULT_CHUNK_BYTES = int(24.5 * 1024 * 1024)
CFP_HARD_LIMIT_BYTES = 25 * 1024 * 1024
WEB_BUILD_DIR = pathlib.Path(__file__).resolve().parent / "web-build"
IO_BUF_BYTES = 4 * 1024 * 1024


def sha256_file(path: pathlib.Path) -> str:
    h = hashlib.sha256()
    with path.open("rb") as f:
        while True:
            buf = f.read(IO_BUF_BYTES)
            if not buf:
                break
            h.update(buf)
    return h.hexdigest()


def find_single(build_dir: pathlib.Path, chapter: str, ext: str) -> pathlib.Path | None:
    preferred = build_dir / f"{chapter}{ext}"
    if preferred.exists():
        return preferred
    matches = [p for p in build_dir.glob(f"*{ext}") if ".part" not in p.name]
    return matches[0] if matches else None


class ChunkedWriter:
    """Streams compressed bytes into fixed-max-size part files."""

    def __init__(self, out_dir: pathlib.Path, base_name: str, chunk_bytes: int, single_name_if_fits: bool = False):
        self.out_dir = out_dir
        self.base_name = base_name
        self.chunk_bytes = chunk_bytes
        self.single_name_if_fits = single_name_if_fits
        self.parts: list[pathlib.Path] = []
        self.total_written = 0
        self._fp = None
        self._cur_size = 0

    def _open_next(self) -> None:
        if self._fp is not None:
            self._fp.close()
        idx = len(self.parts)
        part_path = self.out_dir / f"{self.base_name}.part{idx}"
        self._fp = part_path.open("wb")
        self.parts.append(part_path)
        self._cur_size = 0

    def write(self, data: bytes) -> None:
        mv = memoryview(data)
        offset = 0
        while offset < len(mv):
            if self._fp is None or self._cur_size >= self.chunk_bytes:
                self._open_next()
            avail = self.chunk_bytes - self._cur_size
            take = min(avail, len(mv) - offset)
            self._fp.write(mv[offset : offset + take])
            self._cur_size += take
            self.total_written += take
            offset += take

    def close(self) -> list[str]:
        if self._fp is not None:
            self._fp.close()
            self._fp = None
        if self.single_name_if_fits and len(self.parts) == 1:
            single_path = self.out_dir / self.base_name
            if single_path.exists():
                single_path.unlink()
            self.parts[0].rename(single_path)
            self.parts = [single_path]
        return [p.name for p in self.parts]


def compress_file_to_chunks(src: pathlib.Path, out_dir: pathlib.Path, out_base: str, chunk_bytes: int, level: int) -> dict:
    for old_part in out_dir.glob(src.name + ".part*"):
        old_part.unlink()
    for old_part in out_dir.glob(out_base + ".part*"):
        old_part.unlink()

    raw_size = src.stat().st_size
    sha = hashlib.sha256()
    comp = zlib.compressobj(level=level, wbits=31)
    writer = ChunkedWriter(out_dir, out_base, chunk_bytes)

    with src.open("rb") as f:
        while True:
            buf = f.read(IO_BUF_BYTES)
            if not buf:
                break
            sha.update(buf)
            z = comp.compress(buf)
            if z:
                writer.write(z)

    tail = comp.flush(zlib.Z_FINISH)
    if tail:
        writer.write(tail)

    part_names = writer.close()
    return {
        "file": src.name,
        "size": raw_size,
        "compressedSize": writer.total_written,
        "hash": sha.hexdigest()[:24],
        "compression": "gzip",
        "parts": part_names,
    }


def build_shared_runtime_pack(
    assets_dir: pathlib.Path,
    framework_path: pathlib.Path,
    wasm_path: pathlib.Path,
    chunk_bytes: int,
    level: int,
    force: bool,
) -> dict:
    h = hashlib.sha256()
    fw_bytes = framework_path.read_bytes()
    h.update(fw_bytes)
    with wasm_path.open("rb") as wf:
        while True:
            buf = wf.read(IO_BUF_BYTES)
            if not buf:
                break
            h.update(buf)
    runtime_hash = h.hexdigest()[:16]

    out_base = f"runtime-{runtime_hash}.pak.gz"
    meta_path = assets_dir / f"runtime-{runtime_hash}.json"
    entries = [
        {"kind": "framework", "name": "framework.js", "size": len(fw_bytes), "mime": "application/javascript"},
        {"kind": "wasm", "name": "runtime.wasm", "size": wasm_path.stat().st_size, "mime": "application/wasm"},
    ]
    raw_total = len(fw_bytes) + wasm_path.stat().st_size

    if not force and meta_path.exists():
        try:
            cached = json.loads(meta_path.read_text(encoding="utf-8"))
            part_rels = cached.get("parts", [])
            if (
                cached.get("hash") == runtime_hash
                and cached.get("rawSize") == raw_total
                and part_rels
                and all((assets_dir / pathlib.Path(r).name).exists() for r in part_rels)
            ):
                return cached
        except (OSError, json.JSONDecodeError):
            pass

    for old in assets_dir.glob(out_base + "*"):
        old.unlink()

    comp = zlib.compressobj(level=level, wbits=31)
    writer = ChunkedWriter(assets_dir, out_base, chunk_bytes, single_name_if_fits=True)
    z = comp.compress(fw_bytes)
    if z:
        writer.write(z)
    with wasm_path.open("rb") as wf:
        while True:
            buf = wf.read(IO_BUF_BYTES)
            if not buf:
                break
            z = comp.compress(buf)
            if z:
                writer.write(z)
    tail = comp.flush(zlib.Z_FINISH)
    if tail:
        writer.write(tail)

    part_names = writer.close()
    descriptor = {
        "hash": runtime_hash,
        "rawSize": raw_total,
        "compressedSize": writer.total_written,
        "compression": "gzip",
        "parts": [f"../assets/{name}" for name in part_names],
        "entries": entries,
    }
    meta_path.write_text(json.dumps(descriptor, indent=2) + "\n", encoding="utf-8")
    return descriptor


def deduplicate_streaming_assets(root: pathlib.Path, assets_dir: pathlib.Path, chapter_dirs: list[pathlib.Path]) -> str | None:
    splash_sources = [ch / "StreamingAssets" / "splashscreen.webm" for ch in chapter_dirs if (ch / "StreamingAssets" / "splashscreen.webm").exists()]
    shared_splash = assets_dir / "splashscreen.webm"
    if splash_sources:
        hashes = {sha256_file(p) for p in splash_sources}
        if len(hashes) == 1:
            if not shared_splash.exists() or sha256_file(shared_splash) != next(iter(hashes)):
                shutil.copy2(splash_sources[0], shared_splash)
            return "../assets"
    elif shared_splash.exists():
        return "../assets"
    return None


def data_manifest_is_current(build_dir: pathlib.Path, data_path: pathlib.Path, chunk_bytes: int) -> dict | None:
    manifest_path = build_dir / "chunks.json"
    if not manifest_path.exists():
        return None
    try:
        manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
    except (OSError, json.JSONDecodeError):
        return None
    if manifest.get("format") != "ukpack-v1" or manifest.get("chunkBytes") != chunk_bytes:
        return None
    data_info = manifest.get("data")
    if not data_info or data_info.get("compression") != "gzip":
        return None
    if data_info.get("size") != data_path.stat().st_size:
        return None
    if data_info.get("hash") != sha256_file(data_path)[:24]:
        return None
    parts = data_info.get("parts") or []
    if not parts or not all((build_dir / p).exists() for p in parts):
        return None
    return data_info


def process_chapter_data(ch_dir: pathlib.Path, chunk_bytes: int, level: int, force: bool) -> tuple[str, dict | None]:
    build_dir = ch_dir / "Build"
    data_path = find_single(build_dir, ch_dir.name, ".data")
    if not data_path:
        return ch_dir.name, None

    if not force:
        existing = data_manifest_is_current(build_dir, data_path, chunk_bytes)
        if existing is not None:
            return ch_dir.name, existing

    out_base = f"{data_path.name}.gz"
    info = compress_file_to_chunks(data_path, build_dir, out_base, chunk_bytes, level)
    return ch_dir.name, info


def clean_unneeded_chapter_files(chapter_dirs: list[pathlib.Path], streaming_assets_url: str | None) -> None:
    for ch_dir in chapter_dirs:
        build_dir = ch_dir / "Build"
        if not build_dir.is_dir():
            continue
        for ext in (".data", ".wasm", ".framework.js"):
            p = find_single(build_dir, ch_dir.name, ext)
            if p and p.exists():
                p.unlink()
        if streaming_assets_url:
            sa_dir = ch_dir / "StreamingAssets"
            if sa_dir.is_dir():
                shutil.rmtree(sa_dir)


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=pathlib.Path, default=WEB_BUILD_DIR)
    parser.add_argument("--chunk-mb", type=float, default=24.5)
    parser.add_argument("--level", type=int, default=9, choices=range(1, 10))
    parser.add_argument("--force", action="store_true", help="Recompress even if existing chunks match.")
    parser.add_argument(
        "--clean-unsplit",
        action="store_true",
        help="Remove raw .data/.wasm/duplicate .framework.js and duplicate StreamingAssets (for wrangler pages deploy).",
    )
    args = parser.parse_args()

    chunk_bytes = int(args.chunk_mb * 1024 * 1024)
    if chunk_bytes >= CFP_HARD_LIMIT_BYTES:
        raise SystemExit(f"Chunk size {chunk_bytes} must be strictly < {CFP_HARD_LIMIT_BYTES} bytes.")

    assets_dir = args.root / "assets"
    assets_dir.mkdir(parents=True, exist_ok=True)

    chapter_dirs = sorted(p for p in args.root.iterdir() if p.is_dir() and (p / "Build").is_dir())
    streaming_assets_url = deduplicate_streaming_assets(args.root, assets_dir, chapter_dirs)

    # Deduplicate & pack runtime (framework.js + wasm) across chapters
    runtime_by_chapter: dict[str, dict] = {}
    used_runtime_files: set[str] = set()
    for ch_dir in chapter_dirs:
        build_dir = ch_dir / "Build"
        fw_path = find_single(build_dir, ch_dir.name, ".framework.js")
        wasm_path = find_single(build_dir, ch_dir.name, ".wasm")
        if fw_path and wasm_path:
            rt = build_shared_runtime_pack(assets_dir, fw_path, wasm_path, chunk_bytes, args.level, args.force)
            runtime_by_chapter[ch_dir.name] = rt
            used_runtime_files.add(f"runtime-{rt['hash']}.json")
            for rel in rt["parts"]:
                used_runtime_files.add(pathlib.Path(rel).name)
        else:
            # Reuse already-written runtime from chunks.json if raw sources were cleaned
            manifest_path = build_dir / "chunks.json"
            if manifest_path.exists():
                old = json.loads(manifest_path.read_text(encoding="utf-8"))
                if old.get("runtime"):
                    rt = old["runtime"]
                    runtime_by_chapter[ch_dir.name] = rt
                    used_runtime_files.add(f"runtime-{rt['hash']}.json")
                    for rel in rt.get("parts", []):
                        used_runtime_files.add(pathlib.Path(rel).name)

    for stale_rt in assets_dir.glob("runtime-*"):
        if stale_rt.name not in used_runtime_files:
            stale_rt.unlink()

    # Compress chapter .data bundles in parallel (zlib releases the GIL)
    data_by_chapter: dict[str, dict] = {}
    with concurrent.futures.ThreadPoolExecutor(max_workers=min(8, max(1, len(chapter_dirs)))) as pool:
        futures = [pool.submit(process_chapter_data, ch_dir, chunk_bytes, args.level, args.force) for ch_dir in chapter_dirs]
        for fut in concurrent.futures.as_completed(futures):
            ch_name, data_info = fut.result()
            if data_info is not None:
                data_by_chapter[ch_name] = data_info

    for ch_dir in chapter_dirs:
        build_dir = ch_dir / "Build"
        # Clean legacy uncompressed .wasm.part* / .data.part* leftovers
        for old_wasm_part in build_dir.glob("*.wasm.part*"):
            old_wasm_part.unlink()
        for old_data_part in build_dir.glob("*.data.part*"):
            old_data_part.unlink()

        manifest = {
            "format": "ukpack-v1",
            "chunkBytes": chunk_bytes,
            "compression": "gzip",
        }
        if streaming_assets_url:
            manifest["streamingAssetsUrl"] = streaming_assets_url
        if ch_dir.name in runtime_by_chapter:
            manifest["runtime"] = runtime_by_chapter[ch_dir.name]
        if ch_dir.name in data_by_chapter:
            manifest["data"] = data_by_chapter[ch_dir.name]

        # Ensure entry filenames match the chapter's loader names if shared runtime came from another chapter
        if "runtime" in manifest:
            rt = dict(manifest["runtime"])
            rt["entries"] = [dict(e) for e in rt["entries"]]
            manifest["runtime"] = rt

        (build_dir / "chunks.json").write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")

        d_info = manifest.get("data", {})
        r_info = manifest.get("runtime", {})
        d_parts = len(d_info.get("parts", []))
        r_parts = len(r_info.get("parts", []))
        d_mb = d_info.get("compressedSize", 0) / 1048576
        r_mb = r_info.get("compressedSize", 0) / 1048576
        print(f"[{ch_dir.name}] data={d_mb:.2f} MiB ({d_parts} parts) | runtime={r_mb:.2f} MiB ({r_parts} parts, shared)")

    if args.clean_unsplit:
        clean_unneeded_chapter_files(chapter_dirs, streaming_assets_url)

    # Hard verification: every non-ignored deployable file in web-build must be strictly < 25 MiB
    oversized = []
    for p in args.root.rglob("*"):
        if not p.is_file():
            continue
        if p.parent.name == "Build" and p.suffix in (".data", ".wasm"):
            continue
        if p.stat().st_size >= CFP_HARD_LIMIT_BYTES:
            oversized.append((p, p.stat().st_size))
    if oversized:
        msg = "\n".join(f"  {p}: {sz / 1048576:.2f} MiB" for p, sz in oversized)
        raise SystemExit(f"ERROR: Files exceed Cloudflare Pages 25 MiB limit:\n{msg}")


if __name__ == "__main__":
    main()
