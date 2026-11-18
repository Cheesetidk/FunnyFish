using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using plog;

[ConfigureSingleton(SingletonFlags.NoAutoInstance | SingletonFlags.PersistAutoInstance | SingletonFlags.DestroyDuplicates)]
public class AssetHelper : MonoSingleton<AssetHelper>
{
	private static readonly plog.Logger Log = new plog.Logger("AssetHelper");

	private Dictionary<string, GameObject> prefabCache = new Dictionary<string, GameObject>();

	private void OnEnable()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	public static GameObject LoadPrefab(string address)
	{
#if UNITY_WEBGL
		if (string.IsNullOrEmpty(address))
		{
			Log.Warning("[WebGL] LoadPrefab called with empty address.");
			return null;
		}
		AssetHelper instance = MonoSingleton<AssetHelper>.Instance;
		if (instance != null && instance.prefabCache.TryGetValue(address, out GameObject cached))
		{
			if (cached != null && !cached.Equals(null))
			{
				return cached;
			}
			instance.prefabCache.Remove(address);
		}
		GameObject gameObject = AddressableFallbackMap.Instance?.Resolve<GameObject>(address);
		if (gameObject == null)
		{
			Log.Warning($"[WebGL] Missing fallback prefab for address '{address}'.");
			return null;
		}
		if (instance != null)
		{
			instance.prefabCache[address] = gameObject;
		}
		return gameObject;
#else
		if (MonoSingleton<AssetHelper>.Instance.prefabCache.ContainsKey(address))
		{
			if (!(MonoSingleton<AssetHelper>.Instance.prefabCache[address] == null) && !MonoSingleton<AssetHelper>.Instance.prefabCache[address].Equals(null))
			{
				return MonoSingleton<AssetHelper>.Instance.prefabCache[address];
			}
			MonoSingleton<AssetHelper>.Instance.prefabCache.Remove(address);
		}
		GameObject gameObject = Addressables.LoadAssetAsync<GameObject>(address).WaitForCompletion();
		MonoSingleton<AssetHelper>.Instance.prefabCache.Add(address, gameObject);
		return gameObject;
#endif
	}

	public static GameObject LoadPrefab(AssetReference reference)
	{
		if (reference == null || reference.Equals(null) || reference.RuntimeKey == null || !reference.RuntimeKeyIsValid())
		{
			Log.Warning($"Missing asset reference.\nRuntime key: {reference?.RuntimeKey}");
			return null;
		}
		string key = reference.RuntimeKey.ToString();
#if UNITY_WEBGL
		AssetHelper instance = MonoSingleton<AssetHelper>.Instance;
		if (instance != null && instance.prefabCache.TryGetValue(key, out GameObject cached))
		{
			if (cached != null && !cached.Equals(null))
			{
				return cached;
			}
			instance.prefabCache.Remove(key);
		}
		GameObject gameObject = AddressableFallbackMap.Instance?.Resolve<GameObject>(key);
		if (gameObject == null && !string.IsNullOrEmpty(reference.AssetGUID))
		{
			gameObject = AddressableFallbackMap.Instance?.Resolve<GameObject>(reference.AssetGUID);
		}
		if (gameObject == null)
		{
			Log.Warning($"[WebGL] Missing fallback prefab for AssetReference '{key}'.");
			return null;
		}
		if (instance != null)
		{
			instance.prefabCache[key] = gameObject;
		}
		return gameObject;
#else
		if (MonoSingleton<AssetHelper>.Instance.prefabCache.ContainsKey(key))
		{
			if (!(MonoSingleton<AssetHelper>.Instance.prefabCache[key] == null) && !MonoSingleton<AssetHelper>.Instance.prefabCache[key].Equals(null))
			{
				return MonoSingleton<AssetHelper>.Instance.prefabCache[key];
			}
			MonoSingleton<AssetHelper>.Instance.prefabCache.Remove(key);
		}
		GameObject gameObject = reference.LoadAssetAsync<GameObject>().WaitForCompletion();
		MonoSingleton<AssetHelper>.Instance.prefabCache.Add(key, gameObject);
		return gameObject;
#endif
	}

	public static void SpawnPrefabAsync(string prefab, Vector3 position, Quaternion rotation)
	{
		MonoSingleton<AssetHelper>.Instance.StartCoroutine(MonoSingleton<AssetHelper>.Instance.LoadPrefab(prefab, position, rotation));
	}

	public IEnumerator LoadPrefab(string prefab, Vector3 position, Quaternion rotation)
	{
#if UNITY_WEBGL
		GameObject resolved = LoadPrefab(prefab);
		if (resolved != null)
		{
			Object.Instantiate(resolved, position, rotation);
		}
		yield break;
#else
		AsyncOperationHandle<GameObject> loadOperation = Addressables.LoadAssetAsync<GameObject>(prefab);
		yield return loadOperation;
		Object.Instantiate(loadOperation.Result, position, rotation);
#endif
	}
}
