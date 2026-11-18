using System;
using System.Runtime.InteropServices;
using Steamworks.Data;

namespace Steamworks
{
	internal class ISteamRemoteStorage : SteamInterface
	{
		internal ISteamRemoteStorage(bool IsGameServer)
		{
			SetupInterface(IsGameServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr SteamAPI_SteamRemoteStorage_v016();
#else
		internal static IntPtr SteamAPI_SteamRemoteStorage_v016() => default;
#endif

		public override IntPtr GetUserInterfacePointer()
		{
			return SteamAPI_SteamRemoteStorage_v016();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_FileWrite")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _FileWrite(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile, IntPtr pvData, int cubData);
#else
		private static bool _FileWrite(IntPtr self, string pchFile, IntPtr pvData, int cubData) => default;
#endif

		internal bool FileWrite([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile, IntPtr pvData, int cubData)
		{
			return _FileWrite(Self, pchFile, pvData, cubData);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_FileRead")]
		private static extern int _FileRead(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile, IntPtr pvData, int cubDataToRead);
#else
		private static int _FileRead(IntPtr self, string pchFile, IntPtr pvData, int cubDataToRead) => default;
#endif

		internal int FileRead([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile, IntPtr pvData, int cubDataToRead)
		{
			return _FileRead(Self, pchFile, pvData, cubDataToRead);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_FileWriteAsync")]
		private static extern SteamAPICall_t _FileWriteAsync(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile, IntPtr pvData, uint cubData);
#else
		private static SteamAPICall_t _FileWriteAsync(IntPtr self, string pchFile, IntPtr pvData, uint cubData) => default;
#endif

		internal CallResult<RemoteStorageFileWriteAsyncComplete_t> FileWriteAsync([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile, IntPtr pvData, uint cubData)
		{
			return new CallResult<RemoteStorageFileWriteAsyncComplete_t>(_FileWriteAsync(Self, pchFile, pvData, cubData), base.IsServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_FileReadAsync")]
		private static extern SteamAPICall_t _FileReadAsync(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile, uint nOffset, uint cubToRead);
#else
		private static SteamAPICall_t _FileReadAsync(IntPtr self, string pchFile, uint nOffset, uint cubToRead) => default;
#endif

		internal CallResult<RemoteStorageFileReadAsyncComplete_t> FileReadAsync([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile, uint nOffset, uint cubToRead)
		{
			return new CallResult<RemoteStorageFileReadAsyncComplete_t>(_FileReadAsync(Self, pchFile, nOffset, cubToRead), base.IsServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_FileReadAsyncComplete")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _FileReadAsyncComplete(IntPtr self, SteamAPICall_t hReadCall, IntPtr pvBuffer, uint cubToRead);
#else
		private static bool _FileReadAsyncComplete(IntPtr self, SteamAPICall_t hReadCall, IntPtr pvBuffer, uint cubToRead) => default;
#endif

		internal bool FileReadAsyncComplete(SteamAPICall_t hReadCall, IntPtr pvBuffer, uint cubToRead)
		{
			return _FileReadAsyncComplete(Self, hReadCall, pvBuffer, cubToRead);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_FileForget")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _FileForget(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile);
#else
		private static bool _FileForget(IntPtr self, string pchFile) => default;
#endif

		internal bool FileForget([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile)
		{
			return _FileForget(Self, pchFile);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_FileDelete")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _FileDelete(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile);
#else
		private static bool _FileDelete(IntPtr self, string pchFile) => default;
#endif

		internal bool FileDelete([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile)
		{
			return _FileDelete(Self, pchFile);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_FileShare")]
		private static extern SteamAPICall_t _FileShare(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile);
#else
		private static SteamAPICall_t _FileShare(IntPtr self, string pchFile) => default;
#endif

		internal CallResult<RemoteStorageFileShareResult_t> FileShare([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile)
		{
			return new CallResult<RemoteStorageFileShareResult_t>(_FileShare(Self, pchFile), base.IsServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_SetSyncPlatforms")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetSyncPlatforms(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile, RemoteStoragePlatform eRemoteStoragePlatform);
#else
		private static bool _SetSyncPlatforms(IntPtr self, string pchFile, RemoteStoragePlatform eRemoteStoragePlatform) => default;
#endif

		internal bool SetSyncPlatforms([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile, RemoteStoragePlatform eRemoteStoragePlatform)
		{
			return _SetSyncPlatforms(Self, pchFile, eRemoteStoragePlatform);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_FileWriteStreamOpen")]
		private static extern UGCFileWriteStreamHandle_t _FileWriteStreamOpen(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile);
#else
		private static UGCFileWriteStreamHandle_t _FileWriteStreamOpen(IntPtr self, string pchFile) => default;
#endif

		internal UGCFileWriteStreamHandle_t FileWriteStreamOpen([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile)
		{
			return _FileWriteStreamOpen(Self, pchFile);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_FileWriteStreamWriteChunk")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _FileWriteStreamWriteChunk(IntPtr self, UGCFileWriteStreamHandle_t writeHandle, IntPtr pvData, int cubData);
#else
		private static bool _FileWriteStreamWriteChunk(IntPtr self, UGCFileWriteStreamHandle_t writeHandle, IntPtr pvData, int cubData) => default;
#endif

		internal bool FileWriteStreamWriteChunk(UGCFileWriteStreamHandle_t writeHandle, IntPtr pvData, int cubData)
		{
			return _FileWriteStreamWriteChunk(Self, writeHandle, pvData, cubData);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_FileWriteStreamClose")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _FileWriteStreamClose(IntPtr self, UGCFileWriteStreamHandle_t writeHandle);
#else
		private static bool _FileWriteStreamClose(IntPtr self, UGCFileWriteStreamHandle_t writeHandle) => default;
#endif

		internal bool FileWriteStreamClose(UGCFileWriteStreamHandle_t writeHandle)
		{
			return _FileWriteStreamClose(Self, writeHandle);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_FileWriteStreamCancel")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _FileWriteStreamCancel(IntPtr self, UGCFileWriteStreamHandle_t writeHandle);
#else
		private static bool _FileWriteStreamCancel(IntPtr self, UGCFileWriteStreamHandle_t writeHandle) => default;
#endif

		internal bool FileWriteStreamCancel(UGCFileWriteStreamHandle_t writeHandle)
		{
			return _FileWriteStreamCancel(Self, writeHandle);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_FileExists")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _FileExists(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile);
#else
		private static bool _FileExists(IntPtr self, string pchFile) => default;
#endif

		internal bool FileExists([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile)
		{
			return _FileExists(Self, pchFile);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_FilePersisted")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _FilePersisted(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile);
#else
		private static bool _FilePersisted(IntPtr self, string pchFile) => default;
#endif

		internal bool FilePersisted([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile)
		{
			return _FilePersisted(Self, pchFile);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_GetFileSize")]
		private static extern int _GetFileSize(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile);
#else
		private static int _GetFileSize(IntPtr self, string pchFile) => default;
#endif

		internal int GetFileSize([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile)
		{
			return _GetFileSize(Self, pchFile);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_GetFileTimestamp")]
		private static extern long _GetFileTimestamp(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile);
#else
		private static long _GetFileTimestamp(IntPtr self, string pchFile) => default;
#endif

		internal long GetFileTimestamp([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile)
		{
			return _GetFileTimestamp(Self, pchFile);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_GetSyncPlatforms")]
		private static extern RemoteStoragePlatform _GetSyncPlatforms(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile);
#else
		private static RemoteStoragePlatform _GetSyncPlatforms(IntPtr self, string pchFile) => default;
#endif

		internal RemoteStoragePlatform GetSyncPlatforms([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchFile)
		{
			return _GetSyncPlatforms(Self, pchFile);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_GetFileCount")]
		private static extern int _GetFileCount(IntPtr self);
#else
		private static int _GetFileCount(IntPtr self) => default;
#endif

		internal int GetFileCount()
		{
			return _GetFileCount(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_GetFileNameAndSize")]
		private static extern Utf8StringPointer _GetFileNameAndSize(IntPtr self, int iFile, ref int pnFileSizeInBytes);
#else
		private static Utf8StringPointer _GetFileNameAndSize(IntPtr self, int iFile, ref int pnFileSizeInBytes) => default;
#endif

		internal string GetFileNameAndSize(int iFile, ref int pnFileSizeInBytes)
		{
			return _GetFileNameAndSize(Self, iFile, ref pnFileSizeInBytes);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_GetQuota")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _GetQuota(IntPtr self, ref ulong pnTotalBytes, ref ulong puAvailableBytes);
#else
		private static bool _GetQuota(IntPtr self, ref ulong pnTotalBytes, ref ulong puAvailableBytes) => default;
#endif

		internal bool GetQuota(ref ulong pnTotalBytes, ref ulong puAvailableBytes)
		{
			return _GetQuota(Self, ref pnTotalBytes, ref puAvailableBytes);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_IsCloudEnabledForAccount")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _IsCloudEnabledForAccount(IntPtr self);
#else
		private static bool _IsCloudEnabledForAccount(IntPtr self) => default;
#endif

		internal bool IsCloudEnabledForAccount()
		{
			return _IsCloudEnabledForAccount(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_IsCloudEnabledForApp")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _IsCloudEnabledForApp(IntPtr self);
#else
		private static bool _IsCloudEnabledForApp(IntPtr self) => default;
#endif

		internal bool IsCloudEnabledForApp()
		{
			return _IsCloudEnabledForApp(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_SetCloudEnabledForApp")]
		private static extern void _SetCloudEnabledForApp(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bEnabled);
#else
		private static void _SetCloudEnabledForApp(IntPtr self, bool bEnabled) { }
#endif

		internal void SetCloudEnabledForApp([MarshalAs(UnmanagedType.U1)] bool bEnabled)
		{
			_SetCloudEnabledForApp(Self, bEnabled);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_UGCDownload")]
		private static extern SteamAPICall_t _UGCDownload(IntPtr self, UGCHandle_t hContent, uint unPriority);
#else
		private static SteamAPICall_t _UGCDownload(IntPtr self, UGCHandle_t hContent, uint unPriority) => default;
#endif

		internal CallResult<RemoteStorageDownloadUGCResult_t> UGCDownload(UGCHandle_t hContent, uint unPriority)
		{
			return new CallResult<RemoteStorageDownloadUGCResult_t>(_UGCDownload(Self, hContent, unPriority), base.IsServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_GetUGCDownloadProgress")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _GetUGCDownloadProgress(IntPtr self, UGCHandle_t hContent, ref int pnBytesDownloaded, ref int pnBytesExpected);
#else
		private static bool _GetUGCDownloadProgress(IntPtr self, UGCHandle_t hContent, ref int pnBytesDownloaded, ref int pnBytesExpected) => default;
#endif

		internal bool GetUGCDownloadProgress(UGCHandle_t hContent, ref int pnBytesDownloaded, ref int pnBytesExpected)
		{
			return _GetUGCDownloadProgress(Self, hContent, ref pnBytesDownloaded, ref pnBytesExpected);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_GetUGCDetails")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _GetUGCDetails(IntPtr self, UGCHandle_t hContent, ref AppId pnAppID, [In][Out] ref char[] ppchName, ref int pnFileSizeInBytes, ref SteamId pSteamIDOwner);
#else
		private static bool _GetUGCDetails(IntPtr self, UGCHandle_t hContent, ref AppId pnAppID, ref char[] ppchName, ref int pnFileSizeInBytes, ref SteamId pSteamIDOwner) => default;
#endif

		internal bool GetUGCDetails(UGCHandle_t hContent, ref AppId pnAppID, [In][Out] ref char[] ppchName, ref int pnFileSizeInBytes, ref SteamId pSteamIDOwner)
		{
			return _GetUGCDetails(Self, hContent, ref pnAppID, ref ppchName, ref pnFileSizeInBytes, ref pSteamIDOwner);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_UGCRead")]
		private static extern int _UGCRead(IntPtr self, UGCHandle_t hContent, IntPtr pvData, int cubDataToRead, uint cOffset, UGCReadAction eAction);
#else
		private static int _UGCRead(IntPtr self, UGCHandle_t hContent, IntPtr pvData, int cubDataToRead, uint cOffset, UGCReadAction eAction) => default;
#endif

		internal int UGCRead(UGCHandle_t hContent, IntPtr pvData, int cubDataToRead, uint cOffset, UGCReadAction eAction)
		{
			return _UGCRead(Self, hContent, pvData, cubDataToRead, cOffset, eAction);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_GetCachedUGCCount")]
		private static extern int _GetCachedUGCCount(IntPtr self);
#else
		private static int _GetCachedUGCCount(IntPtr self) => default;
#endif

		internal int GetCachedUGCCount()
		{
			return _GetCachedUGCCount(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_GetCachedUGCHandle")]
		private static extern UGCHandle_t _GetCachedUGCHandle(IntPtr self, int iCachedContent);
#else
		private static UGCHandle_t _GetCachedUGCHandle(IntPtr self, int iCachedContent) => default;
#endif

		internal UGCHandle_t GetCachedUGCHandle(int iCachedContent)
		{
			return _GetCachedUGCHandle(Self, iCachedContent);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_UGCDownloadToLocation")]
		private static extern SteamAPICall_t _UGCDownloadToLocation(IntPtr self, UGCHandle_t hContent, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchLocation, uint unPriority);
#else
		private static SteamAPICall_t _UGCDownloadToLocation(IntPtr self, UGCHandle_t hContent, string pchLocation, uint unPriority) => default;
#endif

		internal CallResult<RemoteStorageDownloadUGCResult_t> UGCDownloadToLocation(UGCHandle_t hContent, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchLocation, uint unPriority)
		{
			return new CallResult<RemoteStorageDownloadUGCResult_t>(_UGCDownloadToLocation(Self, hContent, pchLocation, unPriority), base.IsServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_GetLocalFileChangeCount")]
		private static extern int _GetLocalFileChangeCount(IntPtr self);
#else
		private static int _GetLocalFileChangeCount(IntPtr self) => default;
#endif

		internal int GetLocalFileChangeCount()
		{
			return _GetLocalFileChangeCount(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_GetLocalFileChange")]
		private static extern Utf8StringPointer _GetLocalFileChange(IntPtr self, int iFile, ref RemoteStorageLocalFileChange pEChangeType, ref RemoteStorageFilePathType pEFilePathType);
#else
		private static Utf8StringPointer _GetLocalFileChange(IntPtr self, int iFile, ref RemoteStorageLocalFileChange pEChangeType, ref RemoteStorageFilePathType pEFilePathType) => default;
#endif

		internal string GetLocalFileChange(int iFile, ref RemoteStorageLocalFileChange pEChangeType, ref RemoteStorageFilePathType pEFilePathType)
		{
			return _GetLocalFileChange(Self, iFile, ref pEChangeType, ref pEFilePathType);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_BeginFileWriteBatch")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BeginFileWriteBatch(IntPtr self);
#else
		private static bool _BeginFileWriteBatch(IntPtr self) => default;
#endif

		internal bool BeginFileWriteBatch()
		{
			return _BeginFileWriteBatch(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemoteStorage_EndFileWriteBatch")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _EndFileWriteBatch(IntPtr self);
#else
		private static bool _EndFileWriteBatch(IntPtr self) => default;
#endif

		internal bool EndFileWriteBatch()
		{
			return _EndFileWriteBatch(Self);
		}
	}
}
