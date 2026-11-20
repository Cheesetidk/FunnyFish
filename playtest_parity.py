#!/usr/bin/env python3
"""Automated pixel-and-state parity playtester comparing native ULTRAKILL.exe vs web-build/."""

from __future__ import annotations

import argparse
import ctypes
import ctypes.wintypes as wt
import functools
import html
import http.server
import io
import json
import os
import pathlib
import shutil
import struct
import subprocess
import sys
import threading
import time
import urllib.request
from typing import Any

import numpy as np
import win32con
import win32gui
import win32ui
from PIL import Image
from playwright.sync_api import sync_playwright

ctypes.windll.user32.SetProcessDpiAwarenessContext(-4)

REPO_ROOT = pathlib.Path(__file__).resolve().parent
WEB_BUILD_DIR = REPO_ROOT / "web-build"
STAGED_NATIVE_DIR = REPO_ROOT / ".parity-native"
DEFAULT_OUT_DIR = REPO_ROOT / ".parity-results"
DEFAULT_UK_EXE = pathlib.Path(r"C:\Users\Kamran Oliver\Documents\ULTRAKILL\ULTRAKILL\ULTRAKILL.exe")
PARITY_BRIDGE_CS = REPO_ROOT / "unity-web-port" / "Assets" / "Scripts" / "Assembly-CSharp" / "ParityBridge.cs"
PARITY_AGENT_CSPROJ = REPO_ROOT / ".parity-tools" / "ParityAgent" / "ParityAgent.csproj"
INJECT_CSPROJ = REPO_ROOT / ".parity-tools" / "InjectParity" / "InjectParity.csproj"
PARITY_AGENT_DLL = REPO_ROOT / ".parity-tools" / "ParityAgent" / "bin" / "Release" / "ParityAgent.dll"
INJECT_DLL = REPO_ROOT / ".parity-tools" / "InjectParity" / "bin" / "Release" / "InjectParity.dll"

CHAPTER_SCENES: dict[str, list[str]] = {
    "prelude": ["Tutorial", "Level 0-1", "Level 0-2", "Level 0-3", "Level 0-4", "Level 0-5", "Endless", "uk_construct"],
    "act1": ["Level 1-1", "Level 1-2", "Level 1-3", "Level 1-4", "Level 2-1", "Level 2-2", "Level 2-3", "Level 2-4", "Level 3-1", "Level 3-2"],
    "act2": ["Level 4-1", "Level 4-2", "Level 4-3", "Level 4-4", "Level 5-1", "Level 5-2", "Level 5-3", "Level 5-4", "Level 6-1", "Level 6-2"],
    "act3": ["Level 7-1", "Level 7-2", "Level 7-3", "Level 7-4", "Level 8-1", "Level 8-2", "Level 8-3", "Level 8-4"],
    "secrets": ["Level P-1", "Level P-2", "Level 0-S", "Level 1-S", "Level 2-S", "Level 4-S", "Level 5-S", "Level 7-S", "Level 0-E", "Level 1-E"],
}

QUICK_SCENES = [
    ("prelude", "Level 0-1"),   # Interior + lava + standard HUD
    ("prelude", "Level 0-2"),   # Meatgrinders + ambient lighting
    ("prelude", "uk_construct"), # Water pool + outdoor sky + open arena
    ("act1", "Level 1-1"),      # Limbo false-sky courtyard screens + fountain
    ("act1", "Level 1-2"),      # Limbo burning screens
    ("act1", "Level 2-3"),      # Lust water / rain / neon lighting
    ("act1", "Level 3-1"),      # Gluttony digestive acid intensity
    ("act2", "Level 4-2"),      # Greed desert sand & sun lighting
    ("act2", "Level 5-2"),      # Wrath ocean / water texture & boat
    ("act2", "Level 6-1"),      # Heresy red lighting & architecture
]

# Curated shots per scene beyond standard checkpoint sweeps: (shot_name, pose_dict, weapon_dict)
CURATED_SHOTS: dict[str, list[tuple[str, dict[str, Any], dict[str, Any]]]] = {
    "Level 1-1": [
        ("limbo_courtyard_screens", {"checkpointIndex": 0, "yaw": 0.0, "pitch": -4.0, "hasAngles": True}, {"slot": 1, "variant": 0, "charge": 1.0}),
        ("limbo_corner_hallway", {"checkpointName": "5 - Corner Hallway"}, {"slot": 1, "variant": 0, "charge": 1.0}),
    ],
    "Level 1-2": [
        ("limbo_burning_halls", {"checkpointIndex": 1, "pitch": 0.0}, {"slot": 2, "variant": 1, "charge": 1.0}),
    ],
    "Level 3-1": [
        ("gluttony_acid_room", {"checkpointIndex": 1, "pitch": 8.0}, {"slot": 4, "variant": 0, "charge": 0.45}),
    ],
    "Level 5-2": [
        ("wrath_ocean_surface", {"checkpointIndex": 1, "pitch": 10.0, "hasAngles": True}, {"slot": 5, "variant": 0, "charge": 1.0}),
    ],
    "uk_construct": [
        ("construct_water_and_sky", {"hasCoords": True, "x": -82.3, "y": 39.5, "z": 365.0, "hasAngles": True, "yaw": 0.0, "pitch": 12.0}, {"slot": 1, "variant": 0, "charge": 1.0}),
    ],
}

WEAPON_SWEEP_SHOTS: list[tuple[str, dict[str, Any]]] = [
    ("revolver_piercer_half", {"slot": 1, "variant": 0, "charge": 0.45}),
    ("revolver_marksman", {"slot": 1, "variant": 1, "charge": 1.0}),
    ("revolver_sharpshooter", {"slot": 1, "variant": 2, "charge": 0.55}),
    ("shotgun_core", {"slot": 2, "variant": 0, "charge": 0.6}),
    ("shotgun_pump", {"slot": 2, "variant": 1, "charge": 1.0}),
    ("shotgun_sawedon", {"slot": 2, "variant": 2, "charge": 0.5}),
    ("nailgun_attractor", {"slot": 3, "variant": 0, "charge": 1.0}),
    ("nailgun_overheat", {"slot": 3, "variant": 1, "charge": 0.5}),
    ("railcannon_electric_half", {"slot": 4, "variant": 0, "charge": 0.45}),
    ("railcannon_electric_full", {"slot": 4, "variant": 0, "charge": 1.0}),
    ("railcannon_screwdriver", {"slot": 4, "variant": 1, "charge": 0.7}),
    ("rocket_freezeframe", {"slot": 5, "variant": 0, "charge": 1.0}),
]

IGNORED_WEB_ERRORS = (
    "cdp.cloud.unity3d.com",
    "Failed to load resource: net::ERR_FAILED",
    "AudioListener.cpp(166)",
    "AudioSource.cpp(2305)",
    "getInternalformatParameter: invalid internalformat",
)

CRITICAL_WEBGL_WARNING_SUBSTRINGS = (
    "compressedTexSubImage2D",
    "texImage2D",
    "texSubImage2D",
    "INVALID_ENUM",
    "INVALID_OPERATION",
    "INVALID_VALUE",
    "WebGL: too many errors",
    "GL_INVALID",
    "not found in Build Settings",
    "Exception",
)


def build_parity_prefs(base_prefs_path: pathlib.Path) -> dict[str, Any]:
    prefs = json.loads(base_prefs_path.read_text(encoding="utf-8"))
    prefs.update({
        "selectedSaveSlot": 4,
        "difficulty": 2,
        "fullscreen": False,
        "vSync": True,
        "frameRateLimit": 2,
        "allVolume": 0.0,
        "sfxVolume": 0.0,
        "musicVolume": 0.0,
        "pixelization": 0,
        "textureWarping": 0,
        "vertexWarping": 0,
        "colorCompression": 2,
        "dithering": 0.2,
        "gamma": 1.0,
        "outlineThickness": 1,
        "hudType": 1,
        "hudBackgroundOpacity": 50.0,
        "fieldOfView": 105.0,
        "crossHair": 1,
        "crossHairColor": 1,
        "crossHairHud": 2,
        "weaponIcons": True,
        "armIcons": True,
        "railcannonMeter": True,
        "simplifyEnemies": 0,
        "cameraTilt": False,
        "screenShake": 0.0,
        "majorAssist": True,
        "damageTaken": 0.0,
        "hideMajorAssistPopup": True,
        "hideShotgunPopup": True,
        "cheat.ultrakill.keep-enabled": True,
        "cheat.ultrakill.invincibility": True,
        "cheat.ultrakill.no-weapon-cooldown": True,
        "cheat.ultrakill.disable-enemy-spawns": True,
        "cheat.ultrakill.debug.hide-cheats-status": True,
        "cheatBinding.ultrakill.kill-all-enemies": "<Keyboard>/k",
        "weapon.rev0": 1, "weapon.rev1": 1, "weapon.rev2": 1,
        "weapon.sho0": 1, "weapon.sho1": 1, "weapon.sho2": 1,
        "weapon.nai0": 1, "weapon.nai1": 1, "weapon.nai2": 1,
        "weapon.rai0": 1, "weapon.rai1": 1, "weapon.rai2": 1,
        "weapon.rock0": 1, "weapon.rock1": 1, "weapon.rock2": 1,
        "weapon.arm0": 1, "weapon.arm1": 1, "weapon.arm2": 1,
    })
    return prefs


def make_unlocked_bepis(src: bytes) -> bytes:
    """Clones Slot1 generalprogress.bepis and sets intro/tutorial + all gear fields to unlocked."""
    marker = b"rockCustomizationUnlocked"
    off = src.index(marker) + len(marker)
    val_off = off + 46 + 41 + 4
    buf = bytearray(src)
    buf[val_off + 4] = 1  # introSeen
    buf[val_off + 5] = 1  # tutorialBeat
    for idx in (
        0, 1, 2,      # rev0..2
        5, 6, 7,      # sho0..2
        10, 11, 12,   # nai0..2
        15, 16, 17,   # rai0..2
        19, 20, 21,   # rock0..2
        27, 28,       # arm1..2
    ):
        struct.pack_into("<i", buf, val_off + 8 + idx * 4, 1)
    return bytes(buf)


def ensure_tools_built() -> None:
    need_agent = not PARITY_AGENT_DLL.exists() or PARITY_BRIDGE_CS.stat().st_mtime > PARITY_AGENT_DLL.stat().st_mtime
    if need_agent:
        subprocess.run(["dotnet", "build", str(PARITY_AGENT_CSPROJ), "-c", "Release"], check=True)
    if not INJECT_DLL.exists():
        subprocess.run(["dotnet", "build", str(INJECT_CSPROJ), "-c", "Release"], check=True)


def _junction(link: pathlib.Path, target: pathlib.Path) -> None:
    if link.exists():
        return
    subprocess.run(["cmd", "/c", "mklink", "/J", str(link), str(target)], check=True, stdout=subprocess.DEVNULL)


def _link_or_copy(dst: pathlib.Path, src: pathlib.Path) -> None:
    if dst.exists():
        return
    try:
        os.link(src, dst)
    except OSError:
        shutil.copy2(src, dst)


def stage_native_install(uk_exe: pathlib.Path, prefs: dict[str, Any], bepis_bytes: bytes) -> None:
    ensure_tools_built()
    uk_dir = uk_exe.parent
    STAGED_NATIVE_DIR.mkdir(parents=True, exist_ok=True)
    for name in (uk_exe.name, "UnityPlayer.dll", "WinPixEventRuntime.dll"):
        src = uk_dir / name
        if src.exists():
            _link_or_copy(STAGED_NATIVE_DIR / name, src)
    if (uk_dir / "MonoBleedingEdge").exists():
        _junction(STAGED_NATIVE_DIR / "MonoBleedingEdge", uk_dir / "MonoBleedingEdge")

    src_data = uk_dir / "ULTRAKILL_Data"
    dst_data = STAGED_NATIVE_DIR / "ULTRAKILL_Data"
    dst_data.mkdir(parents=True, exist_ok=True)
    for item in src_data.iterdir():
        if item.name == "Managed":
            continue
        dst = dst_data / item.name
        if item.is_dir():
            _junction(dst, item)
        else:
            _link_or_copy(dst, item)

    dst_managed = dst_data / "Managed"
    if not dst_managed.exists():
        shutil.copytree(src_data / "Managed", dst_managed)
    shutil.copy2(PARITY_AGENT_DLL, dst_managed / "ParityAgent.dll")
    subprocess.run(
        ["dotnet", str(INJECT_DLL), str(dst_managed / "Assembly-CSharp.dll"), str(dst_managed / "ParityAgent.dll")],
        check=True,
        stdout=subprocess.DEVNULL,
    )

    prefs_dir = STAGED_NATIVE_DIR / "Preferences"
    prefs_dir.mkdir(exist_ok=True)
    (prefs_dir / "Prefs.json").write_text(json.dumps(prefs, indent=2), encoding="utf-8")
    (prefs_dir / "LocalPrefs.json").write_text(
        json.dumps({"resolutionWidth": 1280, "resolutionHeight": 720, "fullscreen": False}, indent=2),
        encoding="utf-8",
    )
    slot5 = STAGED_NATIVE_DIR / "Saves" / "Slot5"
    slot5.mkdir(parents=True, exist_ok=True)
    (slot5 / "generalprogress.bepis").write_bytes(bepis_bytes)


def native_rpc(port: int, payload: dict[str, Any], timeout: float = 20.0) -> dict[str, Any]:
    req = urllib.request.Request(
        f"http://127.0.0.1:{port}/",
        data=json.dumps(payload).encode("utf-8"),
        headers={"Content-Type": "application/json"},
        method="POST",
    )
    with urllib.request.urlopen(req, timeout=timeout) as resp:
        return json.loads(resp.read().decode("utf-8"))


def find_pid_hwnd(pid: int) -> int | None:
    found: list[int] = []
    wpid = wt.DWORD()

    def cb(hwnd: int, _: Any) -> bool:
        if win32gui.IsWindowVisible(hwnd):
            ctypes.windll.user32.GetWindowThreadProcessId(hwnd, ctypes.byref(wpid))
            if wpid.value == pid:
                l, t, r, b = win32gui.GetClientRect(hwnd)
                if r - l >= 200 and b - t >= 200:
                    found.append(hwnd)
        return True

    win32gui.EnumWindows(cb, None)
    return found[0] if found else None


def capture_hwnd_png(hwnd: int) -> bytes:
    l, t, r, b = win32gui.GetClientRect(hwnd)
    w, h = r - l, b - t
    hdc = win32gui.GetDC(hwnd)
    mfc = win32ui.CreateDCFromHandle(hdc)
    save = mfc.CreateCompatibleDC()
    bmp = win32ui.CreateBitmap()
    bmp.CreateCompatibleBitmap(mfc, w, h)
    save.SelectObject(bmp)
    ctypes.windll.user32.PrintWindow(hwnd, save.GetSafeHdc(), 3)
    img = Image.frombuffer("RGB", (w, h), bmp.GetBitmapBits(True), "raw", "BGRX", 0, 1)
    win32gui.DeleteObject(bmp.GetHandle())
    save.DeleteDC()
    mfc.DeleteDC()
    win32gui.ReleaseDC(hwnd, hdc)
    if img.size != (1280, 720):
        img = img.resize((1280, 720), Image.BILINEAR)
    buf = io.BytesIO()
    img.save(buf, format="PNG")
    return buf.getvalue()


def wait_native_scene(port: int, scene: str, timeout_s: float = 35.0) -> dict[str, Any]:
    deadline = time.time() + timeout_s
    last_sent = time.time()
    native_rpc(port, {"action": "load_scene", "scene": scene})
    while time.time() < deadline:
        st = native_rpc(port, {"action": "state"})
        if st.get("scene") == scene and (st.get("playerFound") or scene in {"Main Menu", "Intro", "Tutorial", "Intermission1", "Intermission2", "Level 2-S", "CreditsMuseum2"}):
            return st
        # Intro splash coroutine may override early load_scene back to Main Menu; re-trigger once
        if st.get("scene") == "Main Menu" and scene != "Main Menu" and time.time() - last_sent > 1.2:
            native_rpc(port, {"action": "load_scene", "scene": scene})
            last_sent = time.time()
        time.sleep(0.25)
    raise TimeoutError(f"Native timeout loading scene {scene}")


def collect_native_shots(
    uk_exe: pathlib.Path,
    targets: list[tuple[str, str]],
    max_checkpoints: int,
    weapon_sweep_scene: str | None,
    shots_dir: pathlib.Path,
    prefs: dict[str, Any],
    bepis_bytes: bytes,
) -> list[dict[str, Any]]:
    stage_native_install(uk_exe, prefs, bepis_bytes)
    port = 19765
    env = os.environ.copy()
    env["ULTRAKILL_PARITY_PORT"] = str(port)
    proc = subprocess.Popen(
        [str(STAGED_NATIVE_DIR / uk_exe.name), "-screen-width", "1280", "-screen-height", "720", "-screen-fullscreen", "0"],
        cwd=str(STAGED_NATIVE_DIR),
        env=env,
    )
    records: list[dict[str, Any]] = []
    try:
        for _ in range(100):
            try:
                st0 = native_rpc(port, {"action": "state"})
                break
            except Exception:
                time.sleep(0.25)
        else:
            raise RuntimeError("Native ParityAgent failed to start HTTP server.")

        # Wait past initial Intro auto-transition if still on Intro
        if st0.get("scene") == "Intro":
            for _ in range(40):
                st0 = native_rpc(port, {"action": "state"})
                if st0.get("scene") == "Main Menu":
                    break
                time.sleep(0.25)

        hwnd = None
        for _ in range(60):
            hwnd = find_pid_hwnd(proc.pid)
            if hwnd:
                break
            time.sleep(0.2)
        if not hwnd:
            raise RuntimeError("Could not find native ULTRAKILL window handle.")

        for chapter, scene in targets:
            print(f"[native] Loading {chapter}/{scene}...", flush=True)
            st = wait_native_scene(port, scene)
            time.sleep(2.4)
            native_rpc(port, {"action": "setup_parity"})
            time.sleep(0.35)
            st = native_rpc(port, {"action": "state"})

            cps = st.get("checkpoints") or []
            scene_plan: list[tuple[str, dict[str, Any], dict[str, Any]]] = []
            if not st.get("playerFound"):
                scene_plan.append(("overview", {}, {}))
            else:
                # Sample First Room + checkpoints up to max_checkpoints
                indices = [0] if cps else []
                if len(cps) > 1 and max_checkpoints > 1:
                    indices.append(1)
                if len(cps) > 2 and max_checkpoints > 2:
                    indices.append(len(cps) - 1)
                for ci in indices[:max_checkpoints]:
                    cname = cps[ci]["name"].replace(" ", "_").replace("-", "").strip("_")
                    scene_plan.append((f"cp{ci}_{cname[:24]}", {"checkpointIndex": ci, "freeze": True}, {"slot": 1, "variant": 0, "charge": 1.0}))
                if not cps and scene not in CURATED_SHOTS:
                    scene_plan.append(("spawn", {"freeze": True}, {"slot": 1, "variant": 0, "charge": 1.0}))
                for shot_name, pose_req, weap_req in CURATED_SHOTS.get(scene, []):
                    p_req = dict(pose_req)
                    p_req.setdefault("freeze", True)
                    scene_plan.append((shot_name, p_req, weap_req))
                if weapon_sweep_scene and scene == weapon_sweep_scene:
                    base_pose = {"checkpointIndex": 1 if len(cps) > 1 else 0, "pitch": 0.0, "hasAngles": True, "freeze": True}
                    for w_name, w_req in WEAPON_SWEEP_SHOTS:
                        scene_plan.append((f"weapon_{w_name}", base_pose, w_req))

            for shot_id, pose_req, weap_req in scene_plan:
                if pose_req:
                    st_pose = native_rpc(port, {"action": "pose", **pose_req})
                else:
                    st_pose = native_rpc(port, {"action": "state"})
                if weap_req:
                    native_rpc(port, {"action": "weapon", **weap_req})
                    time.sleep(0.85)
                else:
                    time.sleep(0.35)
                final_st = native_rpc(port, {"action": "state"})
                png_bytes = capture_hwnd_png(hwnd)
                safe_scene = scene.replace(" ", "_")
                nat_path = shots_dir / f"{chapter}__{safe_scene}__{shot_id}__native.png"
                nat_path.write_bytes(png_bytes)
                # Lock WebGL to the exact native checkpoint name + world position + rotation!
                cp_idx = pose_req.get("checkpointIndex", -1)
                cp_name = cps[cp_idx]["name"] if 0 <= cp_idx < len(cps) else ""
                exact_pose = (
                    {
                        "checkpointIndex": cp_idx,
                        "checkpointName": cp_name,
                        "hasCoords": True,
                        "x": final_st["x"],
                        "y": final_st["y"],
                        "z": final_st["z"],
                        "hasAngles": True,
                        "yaw": final_st["yaw"],
                        "pitch": final_st["pitch"],
                        "freeze": True,
                    }
                    if final_st.get("playerFound")
                    else {}
                )
                records.append({
                    "chapter": chapter,
                    "scene": scene,
                    "shot_id": shot_id,
                    "pose_req": exact_pose,
                    "weapon_req": weap_req,
                    "native_png": str(nat_path),
                    "native_errors": final_st.get("errors", []),
                    "native_pos": [round(final_st.get("x", 0), 2), round(final_st.get("y", 0), 2), round(final_st.get("z", 0), 2)],
                    "native_weapon": final_st.get("weaponName", ""),
                })
    finally:
        if proc.poll() is None:
            proc.terminate()
            try:
                proc.wait(timeout=5)
            except Exception:
                proc.kill()
    return records


WEB_SEED_JS = """async ({ prefsObj, bepisB64 }) => {
  localStorage.setItem('ultrakill.web.settings.v1', JSON.stringify({
    autoFullscreen: false,
    lockPointerOnInput: false,
    ctrlWSafeCapture: true,
    beforeunloadGuard: false,
    unlockAll: true,
    directLaunchMode: 'level'
  }));
  const raw = atob(bepisB64);
  const bepisBytes = new Uint8Array(raw.length);
  for (let i = 0; i < raw.length; i++) bepisBytes[i] = raw.charCodeAt(i);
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
        '/idbfs/ultrakill-web-shared/Saves',
        '/idbfs/ultrakill-web-shared/Saves/Slot5'
      ]) {
        store.put({ timestamp: now, mode: 16895 }, dir);
      }
      const pBytes = new TextEncoder().encode(JSON.stringify(prefsObj, null, 2));
      store.put({ timestamp: now, mode: 33206, contents: pBytes }, '/idbfs/ultrakill-web-shared/Preferences/Prefs.json');
      store.put({ timestamp: now, mode: 33206, contents: bepisBytes }, '/idbfs/ultrakill-web-shared/Saves/Slot5/generalprogress.bepis');
      tx.oncomplete = () => { db.close(); resolve(true); };
      tx.onerror = () => reject(tx.error);
    };
  });
}"""


def compute_pair_metrics(nat_bytes: bytes, web_bytes: bytes, diff_out_path: pathlib.Path) -> dict[str, Any]:
    nat_img = Image.open(io.BytesIO(nat_bytes)).convert("RGB").resize((1280, 720), Image.BILINEAR)
    web_img = Image.open(io.BytesIO(web_bytes)).convert("RGB").resize((1280, 720), Image.BILINEAR)
    nat = np.asarray(nat_img, dtype=np.float32)
    web = np.asarray(web_img, dtype=np.float32)

    abs_diff = np.abs(nat - web)
    mae = float(abs_diff.mean())
    max_ch_diff = abs_diff.max(axis=2)
    pct_diff_gt25 = float((max_ch_diff > 25.0).mean() * 100.0)

    # Structural grid similarity (64x36 blocks) tolerates minor jitter, catches lighting/texture breaks
    nat_g = (0.299 * nat[:, :, 0] + 0.587 * nat[:, :, 1] + 0.114 * nat[:, :, 2]).reshape(36, 20, 64, 20).mean(axis=(1, 3))
    web_g = (0.299 * web[:, :, 0] + 0.587 * web[:, :, 1] + 0.114 * web[:, :, 2]).reshape(36, 20, 64, 20).mean(axis=(1, 3))
    n_mu, w_mu = float(nat_g.mean()), float(web_g.mean())
    n_var, w_var = float(nat_g.var()), float(web_g.var())
    cov = float(((nat_g - n_mu) * (web_g - w_mu)).mean())
    c1, c2 = (0.01 * 255) ** 2, (0.03 * 255) ** 2
    grid_ssim = ((2 * n_mu * w_mu + c1) * (2 * cov + c2)) / max(1e-6, (n_mu ** 2 + w_mu ** 2 + c1) * (n_var + w_var + c2))

    # White blowout detector (Limbo white walls / Gluttony over-bright acid)
    nat_white = float((nat.min(axis=2) >= 245.0).mean() * 100.0)
    web_white = float((web.min(axis=2) >= 245.0).mean() * 100.0)
    white_clip_delta = abs(web_white - nat_white)

    # Magenta #FF00FF broken-shader check
    web_pink = float(((web[:, :, 0] >= 220) & (web[:, :, 1] <= 40) & (web[:, :, 2] >= 220)).mean() * 100.0)

    # HUD bottom-left + Weapon bottom-right region MAE
    hud_bl_mae = float(abs_diff[470:720, 0:390, :].mean())
    wpn_br_mae = float(abs_diff[260:720, 560:1280, :].mean())

    # 1D vertical stripe anisotropy detector (catches Texture2DArray UV/stripe artifacts)
    nat_lum = 0.299 * nat[:, :, 0] + 0.587 * nat[:, :, 1] + 0.114 * nat[:, :, 2]
    web_lum = 0.299 * web[:, :, 0] + 0.587 * web[:, :, 1] + 0.114 * web[:, :, 2]
    nat_ratio = float(np.abs(np.diff(nat_lum, axis=1)).mean()) / max(1.0, float(np.abs(np.diff(nat_lum, axis=0)).mean()))
    web_ratio = float(np.abs(np.diff(web_lum, axis=1)).mean()) / max(1.0, float(np.abs(np.diff(web_lum, axis=0)).mean()))
    stripe_ratio_delta = abs(web_ratio - nat_ratio)

    # Amplified diff heatmap PNG
    heat = np.zeros_like(abs_diff, dtype=np.uint8)
    mag = np.clip(abs_diff.mean(axis=2) * 3.0, 0, 255).astype(np.uint8)
    heat[:, :, 0] = mag
    heat[:, :, 1] = np.clip(abs_diff.mean(axis=2) * 1.1, 0, 255).astype(np.uint8)
    heat[:, :, 2] = 20
    Image.fromarray(heat).save(diff_out_path)

    return {
        "mae": round(mae, 2),
        "pct_diff_gt25": round(pct_diff_gt25, 2),
        "grid_ssim": round(float(grid_ssim), 3),
        "white_clip_delta": round(white_clip_delta, 2),
        "web_pink_pct": round(web_pink, 3),
        "hud_bl_mae": round(hud_bl_mae, 2),
        "wpn_br_mae": round(wpn_br_mae, 2),
        "stripe_ratio_delta": round(stripe_ratio_delta, 3),
    }


def replay_webgl_shots(
    records: list[dict[str, Any]],
    shots_dir: pathlib.Path,
    prefs: dict[str, Any],
    bepis_bytes: bytes,
    headless: bool,
) -> list[dict[str, Any]]:
    import base64

    class QuietHandler(http.server.SimpleHTTPRequestHandler):
        def log_message(self, format: str, *args: object) -> None:
            pass

    handler = functools.partial(QuietHandler, directory=str(WEB_BUILD_DIR))
    http.server.ThreadingHTTPServer.allow_reuse_address = True
    httpd = http.server.ThreadingHTTPServer(("127.0.0.1", 0), handler)
    port = httpd.server_address[1]
    threading.Thread(target=httpd.serve_forever, daemon=True).start()

    bepis_b64 = base64.b64encode(bepis_bytes).decode("ascii")
    by_scene: dict[tuple[str, str], list[dict[str, Any]]] = {}
    for rec in records:
        by_scene.setdefault((rec["chapter"], rec["scene"]), []).append(rec)

    final_results: list[dict[str, Any]] = []
    with sync_playwright() as p:
        browser = p.chromium.launch(
            headless=headless,
            args=["--mute-audio", "--use-gl=angle", "--use-angle=d3d11", "--enable-webgl", "--ignore-gpu-blocklist"],
        )
        ctx = browser.new_context(viewport={"width": 1280, "height": 720})
        page = ctx.new_page()
        page.goto(f"http://127.0.0.1:{port}/", wait_until="domcontentloaded")
        page.evaluate(WEB_SEED_JS, {"prefsObj": prefs, "bepisB64": bepis_b64})

        for (chapter, scene), shots in by_scene.items():
            console_errors: list[str] = []
            webgl_warnings: list[str] = []

            def on_console(m):
                txt = m.text
                if any(sub in txt for sub in IGNORED_WEB_ERRORS):
                    return
                if m.type == "error":
                    console_errors.append(txt[:220])
                elif any(sub in txt for sub in CRITICAL_WEBGL_WARNING_SUBSTRINGS):
                    webgl_warnings.append(txt[:220])

            def on_pageerror(e):
                console_errors.append(f"pageerror: {str(e)[:200]}")

            page.on("console", on_console)
            page.on("pageerror", on_pageerror)
            try:
                url = f"http://127.0.0.1:{port}/{chapter}/?scene={scene.replace(' ', '%20')}&parity=1"
                page.evaluate("() => { if (window.__ultrakillPrepareNavigation) window.__ultrakillPrepareNavigation(); }")
                page.goto(url, wait_until="domcontentloaded", timeout=90000)

                deadline = time.time() + 90.0
                while time.time() < deadline:
                    st = page.evaluate("window.__ultrakillWebStatus")
                    if st and st.get("ready"):
                        break
                    time.sleep(0.25)

                # Wait for Unity ParityBridge to register and enter scene
                ready_bridge = False
                while time.time() < deadline:
                    try:
                        res = page.evaluate("() => window.__ultrakillParityExec({ action: 'state' })")
                        if res and res.get("scene") == scene and (res.get("playerFound") or scene in {"Main Menu", "Intro", "Tutorial", "Intermission1", "Intermission2", "Level 2-S", "CreditsMuseum2"}):
                            ready_bridge = True
                            break
                    except Exception:
                        pass
                    time.sleep(0.25)

                if not ready_bridge:
                    raise TimeoutError(f"WebGL ParityBridge timeout on {chapter}/{scene}")

                time.sleep(2.4)
                page.evaluate("() => window.__ultrakillParityExec({ action: 'setup_parity' })")
                time.sleep(0.35)

                for rec in shots:
                    shot_id = rec["shot_id"]
                    bridge_errors: list[str] = []
                    if rec["pose_req"]:
                        r_pose = page.evaluate("(r) => window.__ultrakillParityExec({ action: 'pose', ...r })", rec["pose_req"])
                        if r_pose and not r_pose.get("ok", True):
                            bridge_errors.append(f"pose failed: {r_pose.get('error', '')[:160]}")
                    if rec["weapon_req"]:
                        r_wpn = page.evaluate("(r) => window.__ultrakillParityExec({ action: 'weapon', ...r })", rec["weapon_req"])
                        if r_wpn and not r_wpn.get("ok", True):
                            bridge_errors.append(f"weapon failed: {r_wpn.get('error', '')[:160]}")
                        time.sleep(0.85)
                    else:
                        time.sleep(0.35)
                    web_state = page.evaluate("() => window.__ultrakillParityExec({ action: 'state' })")
                    web_png = page.screenshot()
                    safe_scene = scene.replace(" ", "_")
                    web_path = shots_dir / f"{chapter}__{safe_scene}__{shot_id}__web.png"
                    diff_path = shots_dir / f"{chapter}__{safe_scene}__{shot_id}__diff.png"
                    web_path.write_bytes(web_png)

                    nat_bytes = pathlib.Path(rec["native_png"]).read_bytes()
                    metrics = compute_pair_metrics(nat_bytes, web_png, diff_path)
                    issues: list[str] = []
                    if metrics["web_pink_pct"] > 0.5:
                        issues.append(f"Magenta shader error ({metrics['web_pink_pct']}%)")
                    if metrics["grid_ssim"] < 0.72:
                        issues.append(f"Low structural similarity (SSIM={metrics['grid_ssim']})")
                    if metrics["mae"] > 24.0:
                        issues.append(f"High global RGB MAE ({metrics['mae']})")
                    if metrics["white_clip_delta"] > 10.0:
                        issues.append(f"White blowout delta ({metrics['white_clip_delta']}%)")
                    if metrics["hud_bl_mae"] > 28.0:
                        issues.append(f"Bottom-left HUD mismatch (MAE={metrics['hud_bl_mae']})")
                    if metrics["wpn_br_mae"] > 28.0:
                        issues.append(f"Weapon viewmodel/charge mismatch (MAE={metrics['wpn_br_mae']})")
                    if metrics["stripe_ratio_delta"] > 0.65:
                        issues.append(f"Directional stripe anomaly ({metrics['stripe_ratio_delta']})")
                    if console_errors or webgl_warnings:
                        issues.append(f"Console/WebGL alerts ({len(console_errors)} err, {len(webgl_warnings)} warn)")
                    if bridge_errors:
                        issues.extend(bridge_errors)

                    status = "FAIL" if issues else "PASS"
                    print(
                        f"[parity] {status} {scene:14s} :: {shot_id:24s} "
                        f"SSIM={metrics['grid_ssim']:.3f} MAE={metrics['mae']:5.2f} HUD={metrics['hud_bl_mae']:4.1f} "
                        f"WPN={metrics['wpn_br_mae']:4.1f} WhiteD={metrics['white_clip_delta']:4.1f}% "
                        f"{' | ' + '; '.join(issues) if issues else ''}",
                        flush=True,
                    )
                    final_results.append({
                        **rec,
                        "web_png": str(web_path),
                        "diff_png": str(diff_path),
                        "web_pos": [round(web_state.get("x", 0), 2), round(web_state.get("y", 0), 2), round(web_state.get("z", 0), 2)],
                        "web_weapon": web_state.get("weaponName", ""),
                        "metrics": metrics,
                        "console_errors": list(console_errors),
                        "webgl_warnings": list(webgl_warnings),
                        "issues": issues,
                        "passed": status == "PASS",
                    })
            finally:
                page.remove_listener("console", on_console)
                page.remove_listener("pageerror", on_pageerror)
        browser.close()
    httpd.shutdown()
    return final_results


def write_html_report(results: list[dict[str, Any]], out_dir: pathlib.Path) -> pathlib.Path:
    ordered = sorted(results, key=lambda r: (r["passed"], -r["metrics"]["mae"], r["metrics"]["grid_ssim"]))
    passed_cnt = sum(1 for r in results if r["passed"])
    rows_html: list[str] = []
    for r in ordered:
        m = r["metrics"]
        badge_cls = "pass" if r["passed"] else "fail"
        nat_rel = os.path.relpath(r["native_png"], out_dir).replace("\\", "/")
        web_rel = os.path.relpath(r["web_png"], out_dir).replace("\\", "/")
        dif_rel = os.path.relpath(r["diff_png"], out_dir).replace("\\", "/")
        notes = "<br>".join(html.escape(x) for x in (r["issues"] + r["webgl_warnings"][:3] + r["console_errors"][:3]))
        rows_html.append(
            f"<div class='card {badge_cls}'>"
            f"<div class='meta'><b>[{badge_cls.upper()}]</b> {html.escape(r['scene'])} :: <code>{html.escape(r['shot_id'])}</code> "
            f"| SSIM <b>{m['grid_ssim']:.3f}</b> | MAE <b>{m['mae']:.2f}</b> | HUD MAE <b>{m['hud_bl_mae']:.1f}</b> "
            f"| WPN MAE <b>{m['wpn_br_mae']:.1f}</b> | White&Delta; <b>{m['white_clip_delta']:.1f}%</b> "
            f"| Stripe&Delta; <b>{m['stripe_ratio_delta']:.2f}</b> | Weapon: <code>{html.escape(r['web_weapon'])}</code></div>"
            f"{f'<div class=issues>{notes}</div>' if notes else ''}"
            f"<div class='imgs'>"
            f"<figure><figcaption>Native ULTRAKILL.exe</figcaption><img src='{nat_rel}'></figure>"
            f"<figure><figcaption>WebGL Port</figcaption><img src='{web_rel}'></figure>"
            f"<figure><figcaption>3x Diff Heatmap</figcaption><img src='{dif_rel}'></figure>"
            f"</div></div>"
        )

    doc = (
        "<!doctype html><html><head><meta charset='utf-8'><title>ULTRAKILL Native vs WebGL Parity</title>"
        "<style>body{background:#111;color:#eee;font-family:Consolas,monospace;margin:20px}"
        ".card{border:1px solid #333;padding:12px;margin-bottom:18px;background:#1a1a1a}"
        ".card.fail{border-color:#d33}.card.pass{border-color:#2a6}"
        ".meta{margin-bottom:8px;font-size:13px}.issues{color:#ff8080;margin-bottom:8px;font-size:12px}"
        ".imgs{display:grid;grid-template-columns:repeat(3,1fr);gap:10px}"
        "figure{margin:0}figcaption{font-size:11px;color:#aaa;margin-bottom:4px}"
        "img{width:100%;border:1px solid #222;display:block}</style></head><body>"
        f"<h1>ULTRAKILL Native vs WebGL Parity Report ({passed_cnt}/{len(results)} Passed)</h1>"
        + "\n".join(rows_html)
        + "</body></html>"
    )
    report_html = out_dir / "report.html"
    report_html.write_text(doc, encoding="utf-8")
    return report_html


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--uk-exe", type=pathlib.Path, default=DEFAULT_UK_EXE)
    parser.add_argument("--chapters", nargs="+", choices=list(CHAPTER_SCENES.keys()), default=None)
    parser.add_argument("--scenes", nargs="+", default=None)
    parser.add_argument("--quick", action="store_true", help="Run curated 10-scene full-coverage visual/weapon parity suite.")
    parser.add_argument("--max-checkpoints", type=int, default=2)
    parser.add_argument("--weapon-sweep-scene", default="Level 1-1", help="Scene where all weapon slots/variants/charges are compared.")
    parser.add_argument("--headed", action="store_true")
    parser.add_argument("--out", type=pathlib.Path, default=DEFAULT_OUT_DIR)
    args = parser.parse_args()

    if not args.uk_exe.is_file():
        raise FileNotFoundError(f"Native ULTRAKILL.exe not found: {args.uk_exe}")

    uk_dir = args.uk_exe.parent
    prefs = build_parity_prefs(uk_dir / "Preferences" / "Prefs.json")
    bepis_bytes = make_unlocked_bepis((uk_dir / "Saves" / "Slot1" / "generalprogress.bepis").read_bytes())

    scene_filter = set(args.scenes) if args.scenes else None
    if args.quick and not args.chapters and not scene_filter:
        targets = list(QUICK_SCENES)
    else:
        chs = args.chapters or list(CHAPTER_SCENES.keys())
        targets = [
            (ch, sc)
            for ch in chs
            for sc in CHAPTER_SCENES[ch]
            if scene_filter is None or sc in scene_filter
        ]
    if not targets:
        raise ValueError("No matching scenes selected.")

    out_dir = args.out.resolve()
    shots_dir = out_dir / "shots"
    shots_dir.mkdir(parents=True, exist_ok=True)

    t0 = time.time()
    records = collect_native_shots(
        args.uk_exe,
        targets,
        args.max_checkpoints,
        args.weapon_sweep_scene if any(s == args.weapon_sweep_scene for _, s in targets) else None,
        shots_dir,
        prefs,
        bepis_bytes,
    )
    results = replay_webgl_shots(records, shots_dir, prefs, bepis_bytes, not args.headed)
    report_html = write_html_report(results, out_dir)
    (out_dir / "report.json").write_text(json.dumps(results, indent=2), encoding="utf-8")

    passed = sum(1 for r in results if r["passed"])
    print(f"\nParity suite done in {time.time() - t0:.1f}s: {passed}/{len(results)} shots passed")
    print(f"Visual comparison report: {report_html}")
    if passed < len(results):
        sys.exit(1)


if __name__ == "__main__":
    main()
