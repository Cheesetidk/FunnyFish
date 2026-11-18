#if UNITY_WEBGL
using System;

namespace UnityEngine
{
	// Minimal WebGL stand-ins for UnityEngine.Cache / UnityEngine.Caching.
	// Cache lookups always report "not cached" and cache-management calls are no-ops.
	public class Cache
	{
		private readonly string m_Path;

		public Cache(string path)
		{
			m_Path = path;
		}

		public string path => m_Path ?? Application.persistentDataPath;
		public bool valid => true;
		public long maximumAvailableStorageSpace { get; set; }
		public long expirationDelay { get; set; }
	}

	public static class Caching
	{
		private static Cache s_CurrentCacheForWriting = new Cache(null);
		private static readonly Cache s_DefaultCache = new Cache(null);

		public static bool ready => true;
		public static bool compressionEnabled { get; set; }
		public static Cache defaultCache => s_DefaultCache;

		public static Cache currentCacheForWriting
		{
			get => s_CurrentCacheForWriting;
			set => s_CurrentCacheForWriting = value ?? s_DefaultCache;
		}

		public static bool IsVersionCached(CachedAssetBundle bundle) => false;

		public static void ClearOtherCachedVersions(string assetBundleName, Hash128 hash)
		{
		}

		public static bool ClearCachedVersion(string assetBundleName, Hash128 hash) => false;

		public static bool ClearAllCachedVersions(string assetBundleName) => true;

		public static Cache GetCacheByPath(string path) => new Cache(path);

		public static Cache AddCache(string path) => new Cache(path);
	}
}
#endif
