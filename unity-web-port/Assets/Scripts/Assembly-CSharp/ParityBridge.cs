using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Newtonsoft.Json;
using ULTRAKILL.Cheats;
using ULTRAKILL.Portal;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

[Serializable]
public class ParityCheckpointInfo
{
    public int index;
    public string name = "";
    public bool isFirstRoom;
    public float x;
    public float y;
    public float z;
    public float yaw;
}

/// <summary>
/// Deterministic automated parity test bridge shared between WebGL (?parity=1)
/// and the native ULTRAKILL parity harness (ULTRAKILL_PARITY_PORT env var).
/// Dormant unless explicitly activated by test parameters.
/// </summary>
public class ParityBridge : MonoBehaviour
{
    [Serializable]
    public class ParityRequest
    {
        public string id = "";
        public string action = "";
        public string scene = "";
        public int checkpointIndex = -1;
        public string checkpointName = "";
        public bool hasCoords = false;
        public float x;
        public float y;
        public float z;
        public bool hasAngles = false;
        public float yaw;
        public float pitch;
        public bool freeze = true;
        public int slot = -1;
        public int variant = -1;
        public float charge = -1f;
        public bool hideHud = false;
        public bool clearEnemies = true;
        public bool occlusionEnabled = true;
    }

    [Serializable]
    public class ParityResponse
    {
        public string id = "";
        public bool ok = true;
        public string error = "";
        public string scene = "";
        public bool paused;
        public bool playerFound;
        public float x;
        public float y;
        public float z;
        public float yaw;
        public float pitch;
        public int slot = -1;
        public int variant = -1;
        public string weaponName = "";
        public float railCharge = -1f;
        public float fov = -1f;
        public float defaultFov = -1f;
        public float camX;
        public float camY;
        public float camZ;
        public float camPitch;
        public float camYaw;
        public float camRoll;
        public string debugInfo = "";
        public ParityCheckpointInfo[] checkpoints = new ParityCheckpointInfo[0];
        public string[] errors = new string[0];
        public string[] warnings = new string[0];
    }

    private struct TeleportEntry
    {
        public string name;
        public CheckPoint checkpoint;
        public FirstRoomPrefab firstRoom;
        public Transform target;
    }

    private static ParityBridge _instance;
    private readonly List<string> _capturedErrors = new List<string>();
    private readonly List<string> _capturedWarnings = new List<string>();
    private readonly object _logLock = new object();
    private bool _freezeActive;
    private Vector3 _frozenPos;
    private float _frozenYaw;
    private float _frozenPitch;
    private bool _pendingChargeOverride;
    private float _targetNormalizedCharge = -1f;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void UKWeb_ParityResult(string json);
#endif

#if !UNITY_WEBGL
    private HttpListener _listener;
    private Thread _listenThread;
    private readonly ConcurrentQueue<PendingHttp> _httpQueue = new ConcurrentQueue<PendingHttp>();

    private sealed class PendingHttp
    {
        public string Json;
        public HttpListenerResponse Response;
        public ManualResetEventSlim Done;
    }
#endif

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoInit()
    {
        Bootstrap();
    }

    /// <summary>
    /// Entry point invoked automatically by RuntimeInitializeOnLoadMethod or injected hook.
    /// </summary>
    public static void Bootstrap()
    {
        if (_instance != null)
        {
            return;
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        string url = Application.absoluteURL ?? "";
        if (url.IndexOf("parity=1", StringComparison.OrdinalIgnoreCase) < 0)
        {
            return;
        }
#elif !UNITY_EDITOR
        string portStr = Environment.GetEnvironmentVariable("ULTRAKILL_PARITY_PORT");
        if (string.IsNullOrEmpty(portStr))
        {
            return;
        }
#else
        return;
#endif
        GameObject go = new GameObject("__ParityBridge");
        DontDestroyOnLoad(go);
        _instance = go.AddComponent<ParityBridge>();
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        Application.logMessageReceived += OnLog;
        Application.runInBackground = true;
        AudioListener.volume = 0f;

#if !UNITY_WEBGL
        string portStr = Environment.GetEnvironmentVariable("ULTRAKILL_PARITY_PORT");
        if (int.TryParse(portStr, out int port) && port > 0)
        {
            StartHttpServer(port);
        }
#endif
    }

    private void OnDestroy()
    {
        Application.logMessageReceived -= OnLog;
#if !UNITY_WEBGL
        try { _listener?.Stop(); } catch { }
#endif
    }

    private void OnLog(string condition, string stackTrace, LogType type)
    {
        if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert && type != LogType.Warning)
        {
            return;
        }
        lock (_logLock)
        {
            List<string> list = (type == LogType.Warning) ? _capturedWarnings : _capturedErrors;
            if (list.Count < 40)
            {
                list.Add(condition.Length > 220 ? condition.Substring(0, 220) : condition);
            }
        }
    }

    private void Update()
    {
#if !UNITY_WEBGL
        while (_httpQueue.TryDequeue(out PendingHttp item))
        {
            string respJson = ProcessJsonInternal(item.Json);
            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(respJson);
                item.Response.ContentType = "application/json";
                item.Response.ContentLength64 = bytes.Length;
                item.Response.OutputStream.Write(bytes, 0, bytes.Length);
                item.Response.OutputStream.Close();
            }
            catch { }
            finally
            {
                item.Done.Set();
            }
        }
#endif
        ApplyFrameStabilizers();
    }

    private void LateUpdate()
    {
        ApplyFrameStabilizers();
    }

    private void ApplyFrameStabilizers()
    {
        AudioListener.volume = 0f;
#if !UNITY_WEBGL && !UNITY_EDITOR
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
#endif
        if (_freezeActive)
        {
            NewMovement nm = MonoSingleton<NewMovement>.Instance;
            CameraController cc = MonoSingleton<CameraController>.Instance;
            if (nm != null)
            {
                if (nm.hp < 100)
                {
                    nm.GetHealth(100 - nm.hp, true, false, false);
                }
                nm.transform.position = _frozenPos;
                if (nm.rb != null)
                {
                    if (!nm.rb.isKinematic)
                    {
                        nm.rb.velocity = Vector3.zero;
                    }
                    nm.rb.position = _frozenPos;
                }
            }
            if (cc != null)
            {
                if (cc.nm == null) cc.nm = nm;
                if (cc.player == null && nm != null) cc.player = nm.gameObject;
                if (cc.cam == null) cc.cam = cc.GetComponent<Camera>();
                cc.StopZoom();
                cc.ResetToDefaultPos();
                if (cc.cam != null && cc.defaultFov > 1f)
                {
                    cc.cam.fieldOfView = cc.defaultFov;
                }
                cc.ResetCamera(_frozenYaw, _frozenPitch);
                if (cc.player != null)
                {
                    cc.ApplyRotations();
                }
                else
                {
                    cc.transform.localRotation = Quaternion.AngleAxis(-_frozenPitch, Vector3.right);
                }
                cc.StopShake();
            }
        }

        if (_pendingChargeOverride && MonoSingleton<WeaponCharges>.Instance != null && _targetNormalizedCharge >= 0f)
        {
            ApplyNormalizedCharge(_targetNormalizedCharge);
        }
    }

#if !UNITY_WEBGL
    private void StartHttpServer(int port)
    {
        _listener = new HttpListener();
        _listener.Prefixes.Add("http://127.0.0.1:" + port + "/");
        _listener.Start();
        _listenThread = new Thread(HttpLoop) { IsBackground = true };
        _listenThread.Start();
    }

    private void HttpLoop()
    {
        while (_listener != null && _listener.IsListening)
        {
            try
            {
                HttpListenerContext ctx = _listener.GetContext();
                string body = "";
                using (StreamReader sr = new StreamReader(ctx.Request.InputStream, Encoding.UTF8))
                {
                    body = sr.ReadToEnd();
                }
                PendingHttp item = new PendingHttp
                {
                    Json = body,
                    Response = ctx.Response,
                    Done = new ManualResetEventSlim(false),
                };
                _httpQueue.Enqueue(item);
                item.Done.Wait(15000);
            }
            catch
            {
                if (_listener == null || !_listener.IsListening)
                {
                    break;
                }
            }
        }
    }
#endif

    /// <summary>WebGL SendMessage target invoked from Playwright.</summary>
    public void ExecuteJson(string json)
    {
        string result = ProcessJsonInternal(json);
#if UNITY_WEBGL && !UNITY_EDITOR
        UKWeb_ParityResult(result);
#endif
    }

    private string ProcessJsonInternal(string json)
    {
        ParityRequest req = null;
        try
        {
            req = string.IsNullOrEmpty(json) ? new ParityRequest { action = "state" } : JsonConvert.DeserializeObject<ParityRequest>(json);
        }
        catch (Exception ex)
        {
            return JsonConvert.SerializeObject(new ParityResponse { ok = false, error = "Invalid JSON: " + ex.Message });
        }

        ParityResponse resp = new ParityResponse { id = req.id ?? "" };
        try
        {
            switch (req.action)
            {
                case "state":
                    break;
                case "load_scene":
                    HandleLoadScene(req);
                    break;
                case "setup_parity":
                    HandleSetupParity(req);
                    break;
                case "pose":
                    HandlePose(req);
                    break;
                case "weapon":
                    HandleWeapon(req);
                    break;
                case "set_occlusion":
#if UNITY_WEBGL || UNITY_EDITOR
                    if (MonoSingleton<PortalManagerV2>.Instance != null)
                    {
                        MonoSingleton<PortalManagerV2>.Instance.SetPortalOcclusion(req.occlusionEnabled);
                    }
#endif
                    break;
                case "portal_debug":
                    break;
                case "kill_enemies":
                    {
                        EnemyIdentifier[] all = Object.FindObjectsByType<EnemyIdentifier>(FindObjectsSortMode.None);
                        for (int i = 0; i < all.Length; i++)
                        {
                            if (all[i] != null && !all[i].dead)
                            {
                                all[i].InstaKill();
                            }
                        }
                    }
                    break;
                default:
                    resp.ok = false;
                    resp.error = "Unknown action: " + req.action;
                    break;
            }
        }
        catch (Exception ex)
        {
            resp.ok = false;
            resp.error = ex.GetType().Name + ": " + ex.Message + " | " + (ex.StackTrace ?? "");
        }

        PopulateState(resp);
        return JsonConvert.SerializeObject(resp);
    }

    private void HandleLoadScene(ParityRequest req)
    {
        _freezeActive = false;
        _pendingChargeOverride = false;
        lock (_logLock)
        {
            _capturedErrors.Clear();
            _capturedWarnings.Clear();
        }
        if (MonoSingleton<OptionsManager>.Instance != null && MonoSingleton<OptionsManager>.Instance.paused)
        {
            MonoSingleton<OptionsManager>.Instance.UnPause();
        }
        Time.timeScale = 1f;
        SceneHelper.LoadScene(req.scene, true);
    }

    private void HandleSetupParity(ParityRequest req)
    {
        if (MonoSingleton<OptionsManager>.Instance != null)
        {
            if (MonoSingleton<OptionsManager>.Instance.paused)
            {
                MonoSingleton<OptionsManager>.Instance.UnPause();
            }
            MonoSingleton<OptionsManager>.Instance.UnFreeze();
        }
        Time.timeScale = 1f;

        CheatsController cc = MonoSingleton<CheatsController>.Instance;
        CheatsManager cm = MonoSingleton<CheatsManager>.Instance;
        if (cc != null && !cc.cheatsEnabled)
        {
            cc.ActivateCheats();
        }
        if (cc != null && cc.cheatsInfo != null)
        {
            Transform p = ((Component)cc.cheatsInfo).transform.parent;
            if (p != null) p.gameObject.SetActive(false);
            else ((Component)cc.cheatsInfo).gameObject.SetActive(false);
        }
        if (cm != null)
        {
            TryEnableCheat(cm, "ultrakill.keep-enabled");
            TryEnableCheat(cm, "ultrakill.invincibility");
            TryEnableCheat(cm, "ultrakill.disable-enemy-spawns");
            TryEnableCheat(cm, "ultrakill.debug.hide-cheats-status");
            if (req.hideHud)
            {
                TryEnableCheat(cm, "ultrakill.hide-ui");
            }
        }

        if (req.clearEnemies)
        {
            ClearAllEnemies();
        }

        // Ensure FirstRoom falling-elevator activation and HUD panels are uniformly brought up
        PlayerActivator[] activators = Object.FindObjectsByType<PlayerActivator>(FindObjectsSortMode.None);
        for (int i = 0; i < activators.Length; i++)
        {
            if (activators[i] != null)
            {
                activators[i].Activate();
            }
        }
        if (MonoSingleton<PlayerActivatorRelay>.Instance != null)
        {
            PlayerActivatorRelay par = MonoSingleton<PlayerActivatorRelay>.Instance;
            par.CancelInvoke("Activate");
            for (int i = 0; i < 16; i++)
            {
                par.Activate();
            }
        }
        if (MonoSingleton<LevelNamePopup>.Instance != null)
        {
            LevelNamePopup lnp = MonoSingleton<LevelNamePopup>.Instance;
            lnp.CancelInvoke();
            lnp.NameReset();
            if (lnp.layerText != null) lnp.layerText.text = "";
            if (lnp.nameText != null) lnp.nameText.text = "";
        }

        GunSetter gs = MonoSingleton<GunSetter>.Instance;
        if (gs != null)
        {
            gs.ResetWeapons(false);
        }
    }

    private void HandlePose(ParityRequest req)
    {
        NewMovement nm = MonoSingleton<NewMovement>.Instance;
        CameraController cam = MonoSingleton<CameraController>.Instance;
        if (nm == null || cam == null)
        {
            throw new InvalidOperationException("Player/Camera not ready in current scene.");
        }

        if (MonoSingleton<OptionsManager>.Instance != null)
        {
            if (MonoSingleton<OptionsManager>.Instance.paused)
            {
                MonoSingleton<OptionsManager>.Instance.UnPause();
            }
            MonoSingleton<OptionsManager>.Instance.UnFreeze();
        }

        Vector3 targetPos = nm.transform.position;
        float targetYaw = cam.rotationY;
        float targetPitch = req.hasAngles ? req.pitch : 0f;

        if (!string.IsNullOrEmpty(req.checkpointName) || req.checkpointIndex >= 0)
        {
            List<TeleportEntry> entries = BuildTeleportList();
            int resolvedIdx = -1;
            if (!string.IsNullOrEmpty(req.checkpointName))
            {
                for (int i = 0; i < entries.Count; i++)
                {
                    if (string.Equals(entries[i].name, req.checkpointName, StringComparison.OrdinalIgnoreCase))
                    {
                        resolvedIdx = i;
                        break;
                    }
                }
            }
            if (resolvedIdx < 0 && req.checkpointIndex >= 0 && req.checkpointIndex < entries.Count)
            {
                resolvedIdx = req.checkpointIndex;
            }
            if (resolvedIdx >= 0)
            {
                TeleportEntry entry = entries[resolvedIdx];
                ActivateTeleportEntry(entry);
                targetPos = entry.target.position + entry.target.up * 1.25f;
                targetYaw = entry.target.rotation.eulerAngles.y + 0.01f;
            }
            else if (req.checkpointIndex >= entries.Count && !req.hasCoords)
            {
                throw new ArgumentOutOfRangeException("checkpointIndex", "Only " + entries.Count + " teleport targets exist.");
            }
        }
        if (req.hasCoords)
        {
            targetPos = new Vector3(req.x, req.y, req.z);
        }
        if (req.hasAngles)
        {
            targetYaw = req.yaw;
            targetPitch = req.pitch;
        }

        if (nm.sliding)
        {
            nm.StopSlide();
        }
        nm.boost = false;
        nm.GetHealth(100, true, false, false);
        nm.transform.position = targetPos;
        if (nm.rb != null)
        {
            if (!nm.rb.isKinematic)
            {
                nm.rb.velocity = Vector3.zero;
            }
            nm.rb.position = targetPos;
            nm.rb.SetCustomGravityMode(false);
            nm.rb.isKinematic = req.freeze;
        }
        nm.enabled = !req.freeze;

        if (cam.nm == null) cam.nm = nm;
        if (cam.player == null) cam.player = nm.gameObject;
        if (cam.cam == null) cam.cam = cam.GetComponent<Camera>();
        cam.gravityRotation = Quaternion.identity;
        cam.gravityVec = Physics.gravity.normalized;
        cam.rotationOffset = Quaternion.identity;
        cam.ResetCamera(targetYaw, targetPitch);
        cam.ApplyRotations();
        cam.StopShake();

        _freezeActive = req.freeze;
        _frozenPos = targetPos;
        _frozenYaw = targetYaw;
        _frozenPitch = targetPitch;

        if (req.clearEnemies)
        {
            ClearAllEnemies();
        }
        if (MonoSingleton<LevelNamePopup>.Instance != null)
        {
            LevelNamePopup lnp = MonoSingleton<LevelNamePopup>.Instance;
            lnp.CancelInvoke();
            lnp.NameReset();
            if (lnp.layerText != null) lnp.layerText.text = "";
            if (lnp.nameText != null) lnp.nameText.text = "";
        }
        Physics.SyncTransforms();
    }

    private void HandleWeapon(ParityRequest req)
    {
        GunControl gc = MonoSingleton<GunControl>.Instance;
        if (gc == null)
        {
            throw new InvalidOperationException("GunControl not present in current scene.");
        }
        if (req.slot >= 1)
        {
            int? variant = (req.variant >= 0) ? (int?)req.variant : null;
            gc.SwitchWeapon(req.slot, variant, false, false, false);
            if (gc.currentWeapon != null)
            {
                WeaponIcon wi = gc.currentWeapon.GetComponentInChildren<WeaponIcon>(true);
                if (wi != null)
                {
                    wi.UpdateIcon();
                }
            }
        }
        if (req.charge >= 0f)
        {
            CheatsManager cm = MonoSingleton<CheatsManager>.Instance;
            if (cm != null)
            {
                ICheat cooldownCheat = FindCheat(cm, "ultrakill.no-weapon-cooldown");
                if (cooldownCheat != null && cooldownCheat.IsActive)
                {
                    cm.SetCheatActive(cooldownCheat, false, false);
                }
            }
            _pendingChargeOverride = true;
            _targetNormalizedCharge = Mathf.Clamp01(req.charge);
            ApplyNormalizedCharge(_targetNormalizedCharge);
        }
        else
        {
            _pendingChargeOverride = false;
        }
    }

    private static void ApplyNormalizedCharge(float norm)
    {
        WeaponCharges wc = MonoSingleton<WeaponCharges>.Instance;
        if (wc == null)
        {
            return;
        }
        wc.raicharge = norm * 5f;
        wc.rev0charge = norm * 100f;
        wc.rev1charge = norm * 400f;
        wc.rev2charge = norm * 300f;
        wc.shoAltNadeCharge = norm;
        wc.shoSawCharge = norm;
        wc.naiHeatsinks = norm * 2f;
        wc.naiSawHeatsinks = norm;
        wc.naiMagnetCharge = norm * 3f;
        wc.naiZapperRecharge = norm * 5f;
        wc.rocketCannonballCharge = norm;
        wc.rocketNapalmFuel = norm;
    }

    private static ICheat FindCheat(CheatsManager cm, string id)
    {
        FieldInfo field = typeof(CheatsManager).GetField("idToCheat", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (field != null && field.GetValue(cm) is Dictionary<string, ICheat> map && map.TryGetValue(id, out ICheat cheat))
        {
            return cheat;
        }
        return null;
    }

    private static void TryEnableCheat(CheatsManager cm, string id)
    {
        ICheat cheat = FindCheat(cm, id);
        if (cheat != null && !cheat.IsActive)
        {
            cm.SetCheatActive(cheat, true, false);
        }
    }

    private static void ClearAllEnemies()
    {
        EnemyIdentifier[] enemies = Object.FindObjectsByType<EnemyIdentifier>(FindObjectsSortMode.None);
        for (int i = 0; i < enemies.Length; i++)
        {
            EnemyIdentifier e = enemies[i];
            if (e != null && !e.dead)
            {
                e.gameObject.SetActive(false);
            }
        }
    }

    private static List<TeleportEntry> BuildTeleportList()
    {
        List<TeleportEntry> list = new List<TeleportEntry>();
        FirstRoomPrefab firstRoom = Object.FindFirstObjectByType<FirstRoomPrefab>();
        if (firstRoom != null)
        {
            GameObject go = GameObject.Find("__ParityFirstRoomTarget");
            if (go == null)
            {
                go = new GameObject("__ParityFirstRoomTarget");
            }
            go.transform.position = firstRoom.transform.position + new Vector3(0f, -9.75f, -1f);
            go.transform.rotation = firstRoom.transform.rotation;
            list.Add(new TeleportEntry
            {
                name = "First Room",
                target = go.transform,
                firstRoom = firstRoom,
            });
        }

        List<CheckPoint> cps = new List<CheckPoint>(Object.FindObjectsByType<CheckPoint>(FindObjectsSortMode.None));
        cps.Sort(CompareCheckpoints);
        for (int i = 0; i < cps.Count; i++)
        {
            if (cps[i] != null && !cps[i].unteleportable)
            {
                string cpName = (cps[i].toActivate != null) ? cps[i].toActivate.name : cps[i].name;
                list.Add(new TeleportEntry
                {
                    name = cpName,
                    checkpoint = cps[i],
                    target = cps[i].transform,
                });
            }
        }
        return list;
    }

    private static int CompareCheckpoints(CheckPoint a, CheckPoint b)
    {
        if (a == b) return 0;
        List<int> pa = GetHierarchyPath(a.transform);
        List<int> pb = GetHierarchyPath(b.transform);
        int n = Mathf.Min(pa.Count, pb.Count);
        for (int i = 0; i < n; i++)
        {
            if (pa[i] != pb[i]) return pa[i].CompareTo(pb[i]);
        }
        return pa.Count.CompareTo(pb.Count);
    }

    private static List<int> GetHierarchyPath(Transform t)
    {
        List<int> path = new List<int>();
        while (t != null)
        {
            path.Insert(0, t.GetSiblingIndex());
            t = t.parent;
        }
        return path;
    }

    private static void ActivateTeleportEntry(TeleportEntry entry)
    {
        if (entry.checkpoint != null && entry.checkpoint.toActivate != null)
        {
            entry.checkpoint.toActivate.SetActive(true);
            if (entry.checkpoint.doorsToUnlock != null)
            {
                foreach (Door door in entry.checkpoint.doorsToUnlock)
                {
                    if (door == null) continue;
                    if (door.locked) door.Unlock();
                    if (door.startOpen) door.Open();
                }
            }
            entry.checkpoint.onRestart?.Invoke();
        }
        if (entry.firstRoom != null && entry.firstRoom.mainDoor != null && entry.firstRoom.mainDoor.activatedRooms != null)
        {
            foreach (GameObject room in entry.firstRoom.mainDoor.activatedRooms)
            {
                if (room != null) room.SetActive(true);
            }
        }
    }

    private void PopulateState(ParityResponse resp)
    {
        resp.scene = !string.IsNullOrEmpty(SceneHelper.CurrentScene) ? SceneHelper.CurrentScene : SceneManager.GetActiveScene().name;
        resp.paused = MonoSingleton<OptionsManager>.Instance != null && MonoSingleton<OptionsManager>.Instance.paused;

        NewMovement nm = MonoSingleton<NewMovement>.Instance;
        CameraController cam = MonoSingleton<CameraController>.Instance;
        if (nm != null && cam != null)
        {
            resp.playerFound = true;
            resp.x = nm.transform.position.x;
            resp.y = nm.transform.position.y;
            resp.z = nm.transform.position.z;
            resp.yaw = cam.rotationY;
            resp.pitch = cam.rotationX;
            resp.defaultFov = cam.defaultFov;
            if (cam.cam != null)
            {
                resp.fov = cam.cam.fieldOfView;
                Vector3 cp = cam.cam.transform.position;
                Vector3 ce = cam.cam.transform.eulerAngles;
                resp.camX = cp.x;
                resp.camY = cp.y;
                resp.camZ = cp.z;
                resp.camPitch = ce.x;
                resp.camYaw = ce.y;
                resp.camRoll = ce.z;
                var sb = new StringBuilder();
                sb.Append("amb=").Append(RenderSettings.ambientLight).Append(" mode=").Append(RenderSettings.ambientMode).Append(" q=").Append(QualitySettings.GetQualityLevel()).Append(" px=").Append(QualitySettings.pixelLightCount).Append("; ");
                Light[] allLights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
                for (int li = 0; li < allLights.Length; li++)
                {
                    Light lg = allLights[li];
                    if (lg == null || !lg.enabled || !lg.gameObject.activeInHierarchy) continue;
                    float dist = Vector3.Distance(lg.transform.position, cp);
                    if (lg.type == LightType.Directional || dist < 28f)
                    {
                        sb.Append(lg.name).Append("(").Append(lg.type).Append(",i=").Append(lg.intensity.ToString("F2")).Append(",r=").Append(lg.range.ToString("F1")).Append(",d=").Append(dist.ToString("F1")).Append(",c=").Append(lg.color.ToString("F2")).Append(")|");
                    }
                }
                resp.debugInfo = sb.ToString();
#if UNITY_WEBGL || UNITY_EDITOR
                if (MonoSingleton<PortalManagerV2>.Instance != null && MonoSingleton<PortalManagerV2>.Instance.render != null)
                {
                    resp.debugInfo += " || PORTALS: " + MonoSingleton<PortalManagerV2>.Instance.render.GetParityDebugSummary();
                }
#endif
            }
        }

        GunControl gc = MonoSingleton<GunControl>.Instance;
        if (gc != null)
        {
            resp.slot = gc.currentSlotIndex;
            resp.variant = gc.currentVariationIndex;
            resp.weaponName = (gc.currentWeapon != null) ? gc.currentWeapon.name : "";
        }

        if (MonoSingleton<WeaponCharges>.Instance != null)
        {
            resp.railCharge = MonoSingleton<WeaponCharges>.Instance.raicharge;
        }

        List<TeleportEntry> entries = BuildTeleportList();
        var cpList = new ParityCheckpointInfo[entries.Count];
        for (int i = 0; i < entries.Count; i++)
        {
            TeleportEntry e = entries[i];
            cpList[i] = new ParityCheckpointInfo
            {
                index = i,
                name = e.name,
                isFirstRoom = (e.firstRoom != null),
                x = e.target.position.x,
                y = e.target.position.y,
                z = e.target.position.z,
                yaw = e.target.rotation.eulerAngles.y + 0.01f,
            };
        }
        resp.checkpoints = cpList;

        lock (_logLock)
        {
            resp.errors = _capturedErrors.ToArray();
            resp.warnings = _capturedWarnings.ToArray();
        }
    }
}
