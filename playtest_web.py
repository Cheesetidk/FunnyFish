#!/usr/bin/env python3
"""Parallel, zero-death full-game Playwright playtest across all 52 scenes in web-build/."""

from __future__ import annotations

import argparse
import concurrent.futures
import functools
import http.server
import io
import json
import pathlib
import socketserver
import threading
import time
from typing import Any

from PIL import Image
from playwright.sync_api import sync_playwright

REPO_ROOT = pathlib.Path(__file__).resolve().parent
WEB_BUILD_DIR = REPO_ROOT / "web-build"
DEFAULT_OUT_DIR = REPO_ROOT / ".playtest-results"

CHAPTER_SCENES: dict[str, list[str]] = {
    "prelude": [
        "Main Menu", "Intro", "Tutorial",
        "Level 0-1", "Level 0-2", "Level 0-3", "Level 0-4", "Level 0-5",
        "Endless", "uk_construct",
    ],
    "act1": [
        "Level 1-1", "Level 1-2", "Level 1-3", "Level 1-4",
        "Level 2-1", "Level 2-2", "Level 2-3", "Level 2-4",
        "Level 3-1", "Level 3-2",
    ],
    "act2": [
        "Intermission1",
        "Level 4-1", "Level 4-2", "Level 4-3", "Level 4-4",
        "Level 5-1", "Level 5-2", "Level 5-3", "Level 5-4",
        "Level 6-1", "Level 6-2",
    ],
    "act3": [
        "Intermission2",
        "Level 7-1", "Level 7-2", "Level 7-3", "Level 7-4",
        "Level 8-1", "Level 8-2", "Level 8-3", "Level 8-4",
    ],
    "secrets": [
        "Level P-1", "Level P-2",
        "Level 0-S", "Level 1-S", "Level 2-S", "Level 4-S", "Level 5-S", "Level 7-S",
        "Level 0-E", "Level 1-E",
        "CreditsMuseum2", "EarlyAccessEnd",
    ],
}

CUTSCENE_OR_UI_SCENES = {"Main Menu", "Intro", "Intermission1", "Intermission2", "EarlyAccessEnd"}

# Real in-game built-in Cheats + Major Assist so the playtester never dies or softlocks.
PLAYTEST_PREFS: dict[str, Any] = {
    "difficulty": 2,
    "selectedSaveSlot": 0,
    "majorAssist": True,
    "damageTaken": 0.0,
    "hideMajorAssistPopup": True,
    "cheat.ultrakill.keep-enabled": True,
    "cheat.ultrakill.invincibility": True,
    "cheat.ultrakill.no-weapon-cooldown": True,
    "cheatBinding.ultrakill.kill-all-enemies": "<Keyboard>/k",
}

SEED_JS = """async (prefsObj) => {
  localStorage.setItem('ultrakill.web.settings.v1', JSON.stringify({
    autoFullscreen: false,
    lockPointerOnInput: false,
    ctrlWSafeCapture: true,
    beforeunloadGuard: false,
    unlockAll: true,
    directLaunchMode: 'level'
  }));
  await new Promise((resolve, reject) => {
    const req = indexedDB.open('/idbfs', 21);
    req.onupgradeneeded = (e) => {
      const db = e.target.result;
      const tx = e.target.transaction;
      const store = db.objectStoreNames.contains('FILE_DATA')
        ? tx.objectStore('FILE_DATA')
        : db.createObjectStore('FILE_DATA');
      if (!store.indexNames.contains('timestamp')) {
        store.createIndex('timestamp', 'timestamp', { unique: false });
      }
    };
    req.onerror = () => reject(req.error);
    req.onsuccess = () => {
      const db = req.result;
      const tx = db.transaction('FILE_DATA', 'readwrite');
      const store = tx.objectStore('FILE_DATA');
      const now = new Date();
      for (const dir of [
        '/idbfs',
        '/idbfs/ultrakill-web-shared',
        '/idbfs/ultrakill-web-shared/Preferences',
        '/idbfs/ultrakill-web-shared/Saves'
      ]) {
        store.put({ timestamp: now, mode: 16895 }, dir);
      }
      const bytes = new TextEncoder().encode(JSON.stringify(prefsObj, null, 2));
      store.put({ timestamp: now, mode: 33206, contents: bytes }, '/idbfs/ultrakill-web-shared/Preferences/Prefs.json');
      tx.oncomplete = () => { db.close(); resolve(true); };
      tx.onerror = () => reject(tx.error);
    };
  });
}"""

IGNORED_ERROR_SUBSTRINGS = (
    "cdp.cloud.unity3d.com",
    "Failed to load resource: net::ERR_FAILED",
    "AudioListener.cpp(166)",
    "AudioSource.cpp(2305)",
)


class QuietHandler(http.server.SimpleHTTPRequestHandler):
    def log_message(self, format: str, *args: object) -> None:
        pass


def analyze_png(png_bytes: bytes) -> dict[str, Any]:
    img = Image.open(io.BytesIO(png_bytes)).convert("RGB")
    small = img.resize((320, 180), Image.NEAREST)
    get_data = getattr(small, "get_flattened_data", small.getdata)
    pixels = list(get_data())
    total = len(pixels)
    pink = sum(1 for r, g, b in pixels if r >= 220 and g <= 40 and b >= 220)
    non_unity_bg = sum(1 for r, g, b in pixels if abs(r - 35) > 8 or abs(g - 31) > 8 or abs(b - 32) > 8)
    non_black = sum(1 for r, g, b in pixels if r > 12 or g > 12 or b > 12)
    mean_luma = sum(0.299 * r + 0.587 * g + 0.114 * b for r, g, b in pixels) / max(1, total)
    return {
        "pink_pct": round(100.0 * pink / max(1, total), 3),
        "non_bg_pct": round(100.0 * non_unity_bg / max(1, total), 2),
        "non_black_pct": round(100.0 * non_black / max(1, total), 2),
        "mean_luma": round(mean_luma, 1),
        "sample": pixels[::29][:64],
    }


def frame_diff_pct(a_sample: list[tuple[int, int, int]], b_sample: list[tuple[int, int, int]]) -> float:
    if not a_sample or len(a_sample) != len(b_sample):
        return 0.0
    changed = sum(1 for p, q in zip(a_sample, b_sample) if abs(p[0] - q[0]) + abs(p[1] - q[1]) + abs(p[2] - q[2]) > 15)
    return round(100.0 * changed / len(a_sample), 1)


def wait_scene_active(page, scene: str, timeout_s: float = 90.0) -> tuple[bool, float]:
    t0 = time.time()
    deadline = t0 + timeout_s
    ready = False
    while time.time() < deadline:
        try:
            st = page.evaluate("window.__ultrakillWebStatus")
            if st and st.get("ready"):
                ready = True
                break
        except Exception:
            pass
        time.sleep(0.25)
    if not ready:
        return False, time.time() - t0

    # Wait past Unity splash / scene fade-in
    if scene in CUTSCENE_OR_UI_SCENES or scene == "Level 2-S":
        time.sleep(6.5)
    else:
        while time.time() < deadline:
            try:
                cur = page.evaluate("document.querySelector('#unity-canvas')?.style?.cursor || ''")
                if cur == "none":
                    break
            except Exception:
                pass
            time.sleep(0.25)
        time.sleep(1.2)
    return True, time.time() - t0


def exercise_scene(page, chapter: str, scene: str, out_dir: pathlib.Path) -> dict[str, Any]:
    t0 = time.time()
    errors: list[str] = []
    dialogs: list[str] = []
    ignored_count = 0

    def on_dialog(d):
        dialogs.append(f"{d.type}:{d.message}")
        try:
            d.accept()
        except Exception:
            pass

    def on_pageerror(e):
        errors.append(f"pageerror: {str(e)[:200]}")

    def on_console(m):
        nonlocal ignored_count
        txt = m.text
        if m.type == "error" or "Exception" in txt or "not found in Build Settings" in txt:
            if any(sub in txt for sub in IGNORED_ERROR_SUBSTRINGS):
                ignored_count += 1
            else:
                errors.append(f"{m.type}: {txt[:200]}")

    def on_requestfailed(r):
        if any(sub in r.url for sub in IGNORED_ERROR_SUBSTRINGS):
            return
        if "ERR_ABORTED" in str(r.failure) and (r.url.startswith("blob:") or r.url.endswith(".webm")):
            return
        errors.append(f"reqfailed: {r.url} ({r.failure})")

    def on_response(r):
        if r.status >= 400 and not any(sub in r.url for sub in IGNORED_ERROR_SUBSTRINGS):
            errors.append(f"http_{r.status}: {r.url}")

    page.on("dialog", on_dialog)
    page.on("pageerror", on_pageerror)
    page.on("console", on_console)
    page.on("requestfailed", on_requestfailed)
    page.on("response", on_response)

    url = f"http://127.0.0.1:{page._playtest_port}/{chapter}/?scene={scene.replace(' ', '%20')}"
    try:
        try:
            page.evaluate("() => { if (window.__ultrakillPrepareNavigation) window.__ultrakillPrepareNavigation(); }")
        except Exception:
            pass
        page.goto(url, wait_until="domcontentloaded", timeout=90000)
        ok, boot_s = wait_scene_active(page, scene, timeout_s=90.0)
        if not ok:
            errors.append(f"Timeout waiting for scene ready ({boot_s:.1f}s)")

        st = page.evaluate("window.__ultrakillWebStatus") or {}
        if st.get("webglContextLost"):
            errors.append("WebGL context lost")
        for err in st.get("errors") or []:
            errors.append(f"webStatus: {str(err)[:180]}")

        pre_png = page.screenshot()
        pre_stats = analyze_png(pre_png)

        if scene == "Main Menu":
            page.mouse.click(640, 260)
            time.sleep(0.5)
        elif scene in {"Intro", "Intermission1", "Intermission2", "EarlyAccessEnd"}:
            for _ in range(4):
                page.mouse.click(640, 360)
                page.keyboard.press("Space")
                time.sleep(0.45)
        elif scene == "Level 2-S":
            for _ in range(6):
                page.mouse.click(640, 560)
                page.keyboard.press("Space")
                time.sleep(0.35)
        else:
            # Active zero-death gameplay: move, sprint, jump, aim sweep, fire, switch weapons, punch
            page.mouse.click(640, 360)
            time.sleep(0.2)
            page.keyboard.press("Digit1")
            page.keyboard.down("KeyW")
            page.keyboard.down("ShiftLeft")
            page.mouse.down(button="left")
            for dx in (80, -140, 90, 50):
                page.mouse.move(640 + dx, 360)
                time.sleep(0.18)
            page.mouse.up(button="left")
            page.keyboard.press("Space")
            time.sleep(0.2)
            page.keyboard.press("KeyF")
            page.keyboard.press("Digit2")
            page.mouse.click(640, 360, button="right")
            page.keyboard.up("ShiftLeft")
            page.keyboard.up("KeyW")

            # Use built-in Teleport Menu (KeyL) to warp into First Room & a deeper arena/boss room cleanly
            if scene.startswith("Level ") and scene not in {"Level 0-S", "Level 1-S"}:
                for ck_y in (205, 305):
                    page.keyboard.press("KeyL")
                    time.sleep(0.25)
                    page.mouse.click(640, ck_y)
                    time.sleep(0.45)
                    page.keyboard.down("KeyW")
                    page.mouse.down(button="left")
                    for dx in (110, -160, 70):
                        page.mouse.move(640 + dx, 350)
                        time.sleep(0.18)
                    page.mouse.up(button="left")
                    page.keyboard.up("KeyW")
                    page.keyboard.press("KeyK")  # Kill All Enemies after testing combat
                    time.sleep(0.25)

            # Quick Pause -> Resume check
            page.keyboard.press("Escape")
            time.sleep(0.25)
            page.keyboard.press("Escape")
            time.sleep(0.2)

        post_png = page.screenshot()
        post_stats = analyze_png(post_png)
        delta_pct = frame_diff_pct(pre_stats["sample"], post_stats["sample"])

        if post_stats["pink_pct"] > 0.5:
            errors.append(f"High #FF00FF magenta pixel ratio: {post_stats['pink_pct']}%")
        if post_stats["non_bg_pct"] < 1.0:
            errors.append(f"Canvas appears stuck on solid background ({post_stats['non_bg_pct']}% non-bg)")

        safe_name = f"{chapter}__{scene.replace(' ', '_')}.png"
        (out_dir / "screenshots" / safe_name).write_bytes(post_png)

        passed = (len(errors) == 0 and len(dialogs) == 0)
        return {
            "chapter": chapter,
            "scene": scene,
            "passed": passed,
            "boot_s": round(boot_s, 2),
            "elapsed_s": round(time.time() - t0, 2),
            "pink_pct": post_stats["pink_pct"],
            "non_bg_pct": post_stats["non_bg_pct"],
            "frame_delta_pct": delta_pct,
            "ignored_msgs": ignored_count,
            "dialogs": dialogs,
            "errors": errors,
        }
    finally:
        page.remove_listener("dialog", on_dialog)
        page.remove_listener("pageerror", on_pageerror)
        page.remove_listener("console", on_console)
        page.remove_listener("requestfailed", on_requestfailed)
        page.remove_listener("response", on_response)


def run_chapter_worker(chapter: str, scenes: list[str], port: int, headless: bool, out_dir: pathlib.Path) -> list[dict[str, Any]]:
    results: list[dict[str, Any]] = []
    with sync_playwright() as p:
        browser = p.chromium.launch(
            headless=headless,
            args=["--use-gl=angle", "--use-angle=swiftshader", "--enable-webgl", "--ignore-gpu-blocklist"],
        )
        ctx = browser.new_context(viewport={"width": 1280, "height": 720})
        page = ctx.new_page()
        page._playtest_port = port

        # Seed zero-death Playtest Prefs + Unlock All once per context
        page.goto(f"http://127.0.0.1:{port}/", wait_until="domcontentloaded")
        page.evaluate(SEED_JS, PLAYTEST_PREFS)

        for idx, scene in enumerate(scenes, 1):
            res = exercise_scene(page, chapter, scene, out_dir)
            status = "PASS" if res["passed"] else "FAIL"
            print(
                f"[{chapter} {idx}/{len(scenes)}] {status} {scene:16s} "
                f"boot={res['boot_s']:4.1f}s total={res['elapsed_s']:4.1f}s "
                f"pink={res['pink_pct']:.2f}% delta={res['frame_delta_pct']:5.1f}% "
                f"{'ERR=' + str(res['errors']) if res['errors'] else ''}",
                flush=True,
            )
            results.append(res)
        browser.close()
    return results


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--chapters", nargs="+", choices=list(CHAPTER_SCENES.keys()), default=list(CHAPTER_SCENES.keys()))
    parser.add_argument("--scenes", nargs="+", default=None, help="Filter to specific scene names.")
    parser.add_argument("--workers", type=int, default=5, help="Parallel Chromium chapter workers (default: 5).")
    parser.add_argument("--headed", action="store_true", help="Show Chromium windows instead of headless.")
    parser.add_argument("--out", type=pathlib.Path, default=DEFAULT_OUT_DIR)
    args = parser.parse_args()

    out_dir = args.out.resolve()
    (out_dir / "screenshots").mkdir(parents=True, exist_ok=True)

    handler = functools.partial(QuietHandler, directory=str(WEB_BUILD_DIR))
    http.server.ThreadingHTTPServer.allow_reuse_address = True
    http.server.ThreadingHTTPServer.daemon_threads = True
    httpd = http.server.ThreadingHTTPServer(("127.0.0.1", 0), handler)
    port = httpd.server_address[1]
    threading.Thread(target=httpd.serve_forever, daemon=True).start()

    t0 = time.time()
    all_results: list[dict[str, Any]] = []
    scene_filter = set(args.scenes) if args.scenes else None
    jobs_list = [
        (ch, [s for s in CHAPTER_SCENES[ch] if scene_filter is None or s in scene_filter])
        for ch in args.chapters
    ]
    jobs_list = [(ch, scs) for ch, scs in jobs_list if scs]
    max_workers = max(1, min(args.workers, len(jobs_list)))
    with concurrent.futures.ThreadPoolExecutor(max_workers=max_workers) as pool:
        futs = [
            pool.submit(run_chapter_worker, ch, scs, port, not args.headed, out_dir)
            for ch, scs in jobs_list
        ]
        for fut in concurrent.futures.as_completed(futs):
            all_results.extend(fut.result())

    elapsed = time.time() - t0
    passed = [r for r in all_results if r["passed"]]
    failed = [r for r in all_results if not r["passed"]]
    report = {
        "total_scenes": len(all_results),
        "passed": len(passed),
        "failed": len(failed),
        "wall_time_s": round(elapsed, 2),
        "results": all_results,
    }
    report_path = out_dir / "report.json"
    report_path.write_text(json.dumps(report, indent=2), encoding="utf-8")

    print("\n=== PLAYTEST SUMMARY ===", flush=True)
    print(f"Scenes tested: {len(all_results)} | Passed: {len(passed)} | Failed: {len(failed)} | Time: {elapsed:.1f}s", flush=True)
    print(f"Report: {report_path}", flush=True)
    if failed:
        for r in failed:
            print(f"  FAILED {r['chapter']}/{r['scene']}: errors={r['errors']} dialogs={r['dialogs']}", flush=True)
        raise SystemExit(1)


if __name__ == "__main__":
    main()
