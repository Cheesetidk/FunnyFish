using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Unity.Services.Analytics.Internal
{
	internal class DiskCache : IDiskCache
	{
		internal const string k_FileHeaderString = "UGSEventCache";

		internal const int k_CacheFileVersionOne = 1;

		private readonly string k_CacheFilePath;

		private readonly IFileSystemCalls k_SystemCalls;

		private readonly long k_CacheFileMaximumSize;

		internal DiskCache(IFileSystemCalls systemCalls)
		{
			if (systemCalls.CanAccessFileSystem())
			{
				k_CacheFilePath = Application.persistentDataPath + "/eventcache";
			}
			k_SystemCalls = systemCalls;
			k_CacheFileMaximumSize = 5242880L;
		}

		internal DiskCache(string cacheFilePath, IFileSystemCalls systemCalls, long maximumFileSize)
		{
			k_CacheFilePath = cacheFilePath;
			k_SystemCalls = systemCalls;
			k_CacheFileMaximumSize = maximumFileSize;
		}

		public void Write(List<int> eventEndIndices, Stream payload)
		{
			if (eventEndIndices.Count <= 0 || !k_SystemCalls.CanAccessFileSystem())
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < eventEndIndices.Count; i++)
			{
				if (eventEndIndices[i] < k_CacheFileMaximumSize)
				{
					num = eventEndIndices[i];
					num2 = i + 1;
				}
			}
			using Stream output = k_SystemCalls.OpenFileForWriting(k_CacheFilePath);
			using BinaryWriter binaryWriter = new BinaryWriter(output);
			binaryWriter.Write("UGSEventCache");
			binaryWriter.Write(1);
			binaryWriter.Write(num2);
			for (int j = 0; j < num2; j++)
			{
				binaryWriter.Write(eventEndIndices[j]);
			}
			long position = payload.Position;
			payload.Position = 0L;
			for (int k = 0; k < num; k++)
			{
				binaryWriter.Write((byte)payload.ReadByte());
			}
			payload.Position = position;
		}

		public void Clear()
		{
			if (k_SystemCalls.CanAccessFileSystem() && k_SystemCalls.FileExists(k_CacheFilePath))
			{
				k_SystemCalls.DeleteFile(k_CacheFilePath);
			}
		}

		public bool Read(List<int> eventEndIndices, Stream buffer)
		{
			if (k_SystemCalls.CanAccessFileSystem() && k_SystemCalls.FileExists(k_CacheFilePath))
			{
				using Stream input = k_SystemCalls.OpenFileForReading(k_CacheFilePath);
				using BinaryReader binaryReader = new BinaryReader(input);
				try
				{
					if (binaryReader.ReadString() == "UGSEventCache")
					{
						int num = binaryReader.ReadInt32();
						if (num == 1)
						{
							ReadVersionOneCacheFile(in eventEndIndices, binaryReader, in buffer);
							return true;
						}
						Debug.LogWarning($"Unable to read event cache file: unknown file format version {num}");
						Clear();
					}
					else
					{
						Debug.LogWarning("Unable to read event cache file: corrupt");
						Clear();
					}
				}
				catch (Exception)
				{
					Debug.LogWarning("Unable to read event cache file: corrupt");
					Clear();
				}
			}
			return false;
		}

		private void ReadVersionOneCacheFile(in List<int> eventEndIndices, BinaryReader reader, in Stream buffer)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				int item = reader.ReadInt32();
				eventEndIndices.Add(item);
			}
			buffer.SetLength(0L);
			buffer.Position = 0L;
			reader.BaseStream.CopyTo(buffer);
		}
	}
}
