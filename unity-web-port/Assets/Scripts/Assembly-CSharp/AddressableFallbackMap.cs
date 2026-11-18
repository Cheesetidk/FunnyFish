using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AddressableFallbackMap", menuName = "ULTRAKILL/Addressable Fallback Map")]
public class AddressableFallbackMap : ScriptableObject
{
	[Serializable]
	public struct Entry
	{
		public string key;
		public UnityEngine.Object asset;
	}

	private static AddressableFallbackMap _instance;
	private static bool _searchedInstance;

	public List<Entry> entries = new List<Entry>();

	private Dictionary<string, UnityEngine.Object> _map;

	public static AddressableFallbackMap Instance
	{
		get
		{
			if (_instance == null && (!_searchedInstance || Application.isEditor))
			{
				_searchedInstance = true;
				_instance = Resources.Load<AddressableFallbackMap>("AddressableFallbackMap");
			}
			return _instance;
		}
	}

	private void OnEnable()
	{
		_map = null;
		EnsureMap();
	}

	public void EnsureMap()
	{
		if (_map == null)
		{
			RebuildMap();
		}
	}

	public void RebuildMap()
	{
		if (_map == null)
		{
			_map = new Dictionary<string, UnityEngine.Object>(StringComparer.OrdinalIgnoreCase);
		}
		else
		{
			_map.Clear();
		}

		if (entries == null)
		{
			return;
		}

		for (int i = 0; i < entries.Count; i++)
		{
			Entry entry = entries[i];
			if (!string.IsNullOrEmpty(entry.key) && entry.asset != null)
			{
				_map[entry.key] = entry.asset;
			}
		}
	}

	public T Resolve<T>(string key) where T : UnityEngine.Object
	{
		if (string.IsNullOrEmpty(key))
		{
			return null;
		}

		EnsureMap();

		if (!_map.TryGetValue(key, out UnityEngine.Object asset) || asset == null)
		{
			int bracketIndex = key.IndexOf('[');
			if (bracketIndex > 0)
			{
				string baseKey = key.Substring(0, bracketIndex);
				_map.TryGetValue(baseKey, out asset);
			}
		}

		if (asset == null)
		{
			return null;
		}

		if (asset is T typed)
		{
			return typed;
		}

		if (typeof(Component).IsAssignableFrom(typeof(T)) && asset is GameObject go)
		{
			return go.GetComponent<T>();
		}

		return null;
	}
}
