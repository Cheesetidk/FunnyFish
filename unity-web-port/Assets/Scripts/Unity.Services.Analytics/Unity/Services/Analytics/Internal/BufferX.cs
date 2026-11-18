using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace Unity.Services.Analytics.Internal
{
	internal class BufferX : IBuffer
	{
		private const long k_UploadBatchMaximumSizeInBytes = 4194304L;

		private const string k_SecondDateFormat = "yyyy-MM-dd HH:mm:ss zzz";

		private const string k_MillisecondDateFormat = "yyyy-MM-dd HH:mm:ss.fff zzz";

		private readonly byte[] k_WorkingBuffer;

		private readonly char[] k_WorkingCharacterBuffer;

		private readonly byte[] k_BufferHeader;

		private readonly byte[] k_HeaderEventName;

		private readonly byte[] k_HeaderUserName;

		private readonly byte[] k_HeaderSessionID;

		private readonly byte[] k_HeaderEventUUID;

		private readonly byte[] k_HeaderTimestamp;

		private readonly byte[] k_HeaderEventVersion;

		private readonly byte[] k_HeaderInstallationID;

		private readonly byte[] k_HeaderPlayerID;

		private readonly byte[] k_HeaderOpenEventParams;

		private readonly byte[] k_CloseEvent;

		private readonly byte k_Quote;

		private readonly byte[] k_QuoteColon;

		private readonly byte[] k_QuoteComma;

		private readonly byte[] k_Comma;

		private readonly byte[] k_OpenBrace;

		private readonly byte[] k_CloseBraceComma;

		private readonly byte[] k_OpenBracket;

		private readonly byte[] k_CloseBracketComma;

		private readonly byte[] k_True;

		private readonly byte[] k_False;

		private readonly IBufferSystemCalls m_SystemCalls;

		private readonly IDiskCache m_DiskCache;

		private IBufferIds m_Ids;

		private readonly List<int> m_EventEnds;

		private MemoryStream m_SpareBuffer;

		private MemoryStream m_Buffer;

		public int Length => (int)m_Buffer.Length;

		internal int EventsRecorded => m_EventEnds.Count;

		internal IReadOnlyList<int> EventEndIndices => m_EventEnds;

		internal byte[] RawContents => m_Buffer.ToArray();

		public BufferX(IBufferSystemCalls eventIdGenerator, IDiskCache diskCache)
		{
			m_Buffer = new MemoryStream(4194304);
			m_SpareBuffer = new MemoryStream(4194304);
			m_EventEnds = new List<int>();
			m_SystemCalls = eventIdGenerator;
			m_DiskCache = diskCache;
			k_WorkingBuffer = new byte[4194304];
			k_WorkingCharacterBuffer = new char[4194304];
			k_BufferHeader = Encoding.UTF8.GetBytes("{\"eventList\":[");
			k_HeaderEventName = Encoding.UTF8.GetBytes("{\"eventName\":\"");
			k_HeaderUserName = Encoding.UTF8.GetBytes("\",\"userID\":\"");
			k_HeaderSessionID = Encoding.UTF8.GetBytes("\",\"sessionID\":\"");
			k_HeaderEventUUID = Encoding.UTF8.GetBytes("\",\"eventUUID\":\"");
			k_HeaderTimestamp = Encoding.UTF8.GetBytes("\",\"eventTimestamp\":\"");
			k_HeaderEventVersion = Encoding.UTF8.GetBytes("\"eventVersion\":");
			k_HeaderInstallationID = Encoding.UTF8.GetBytes("\"unityInstallationID\":\"");
			k_HeaderPlayerID = Encoding.UTF8.GetBytes("\"unityPlayerID\":\"");
			k_HeaderOpenEventParams = Encoding.UTF8.GetBytes("\"eventParams\":{");
			k_CloseEvent = Encoding.UTF8.GetBytes("}},");
			k_Quote = Encoding.UTF8.GetBytes("\"")[0];
			k_QuoteColon = Encoding.UTF8.GetBytes("\":");
			k_QuoteComma = Encoding.UTF8.GetBytes("\",");
			k_Comma = Encoding.UTF8.GetBytes(",");
			k_OpenBrace = Encoding.UTF8.GetBytes("{");
			k_CloseBraceComma = Encoding.UTF8.GetBytes("},");
			k_OpenBracket = Encoding.UTF8.GetBytes("[");
			k_CloseBracketComma = Encoding.UTF8.GetBytes("],");
			k_True = Encoding.UTF8.GetBytes("true");
			k_False = Encoding.UTF8.GetBytes("false");
			ClearBuffer();
		}

		public void InjectIds(IBufferIds ids)
		{
			m_Ids = ids;
		}

		private void WriteString(in string value)
		{
			int bytes = Encoding.UTF8.GetBytes(value, 0, Mathf.Min(value.Length, k_WorkingBuffer.Length), k_WorkingBuffer, 0);
			m_Buffer.Write(k_WorkingBuffer, 0, bytes);
		}

		private void WriteByte(in byte value)
		{
			m_Buffer.WriteByte(value);
		}

		private void WriteBytes(in byte[] bytes)
		{
			m_Buffer.Write(bytes, 0, bytes.Length);
		}

		private void WriteName(string name)
		{
			if (name != null)
			{
				WriteByte(in k_Quote);
				WriteString(in name);
				WriteBytes(in k_QuoteColon);
			}
		}

		public void PushStartEvent(string name, DateTime datetime, long? eventVersion, bool addPlayerIdsToEventBody)
		{
			WriteBytes(in k_HeaderEventName);
			WriteString(in name);
			WriteBytes(in k_HeaderUserName);
			WriteString(m_Ids.UserId);
			WriteBytes(in k_HeaderSessionID);
			WriteString(m_Ids.SessionId);
			WriteBytes(in k_HeaderEventUUID);
			WriteString(m_SystemCalls.GenerateGuid());
			WriteBytes(in k_HeaderTimestamp);
			WriteString(SerializeDateTime(datetime));
			WriteBytes(in k_QuoteComma);
			if (eventVersion.HasValue)
			{
				WriteBytes(in k_HeaderEventVersion);
				WriteString(eventVersion.ToString());
				WriteBytes(in k_Comma);
			}
			if (addPlayerIdsToEventBody)
			{
				WriteBytes(in k_HeaderInstallationID);
				WriteString(m_Ids.InstallId);
				WriteBytes(in k_QuoteComma);
				if (!string.IsNullOrEmpty(m_Ids.PlayerId))
				{
					WriteBytes(in k_HeaderPlayerID);
					WriteString(m_Ids.PlayerId);
					WriteBytes(in k_QuoteComma);
				}
			}
			WriteBytes(in k_HeaderOpenEventParams);
		}

		private void StripTrailingCommaIfNecessary()
		{
			m_Buffer.Seek(-1L, SeekOrigin.End);
			if ((ushort)m_Buffer.ReadByte() == 44)
			{
				m_Buffer.Seek(-1L, SeekOrigin.Current);
				m_Buffer.SetLength(m_Buffer.Length - 1);
			}
		}

		public void PushEndEvent()
		{
			StripTrailingCommaIfNecessary();
			WriteBytes(in k_CloseEvent);
			int num = (int)m_Buffer.Length;
			if ((long)((m_EventEnds.Count > 0) ? (num - m_EventEnds[m_EventEnds.Count - 1]) : num) > 4194304L)
			{
				Debug.LogWarning($"Detected event that would be too big to upload (greater than {4096L}KB in size), discarding it to prevent blockage.");
				int num2 = ((m_EventEnds.Count > 0) ? m_EventEnds[m_EventEnds.Count - 1] : k_BufferHeader.Length);
				m_Buffer.SetLength(num2);
				m_Buffer.Position = num2;
			}
			else
			{
				m_EventEnds.Add(num);
			}
		}

		public void PushObjectStart(string name = null)
		{
			WriteName(name);
			WriteBytes(in k_OpenBrace);
		}

		public void PushObjectEnd()
		{
			StripTrailingCommaIfNecessary();
			WriteBytes(in k_CloseBraceComma);
		}

		public void PushArrayStart(string name)
		{
			WriteName(name);
			WriteBytes(in k_OpenBracket);
		}

		public void PushArrayEnd()
		{
			StripTrailingCommaIfNecessary();
			WriteBytes(in k_CloseBracketComma);
		}

		public void PushDouble(double val, string name = null)
		{
			WriteName(name);
			WriteString(val.ToString(CultureInfo.InvariantCulture));
			WriteBytes(in k_Comma);
		}

		public void PushFloat(float val, string name = null)
		{
			WriteName(name);
			WriteString(val.ToString(CultureInfo.InvariantCulture));
			WriteBytes(in k_Comma);
		}

		public void PushString(string value, string name = null)
		{
			if (Encoding.UTF8.GetByteCount(value) < k_WorkingBuffer.Length)
			{
				int num = 0;
				for (int i = 0; i < value.Length; i++)
				{
					char c = value[i];
					if (char.IsControl(c))
					{
						int num2 = Convert.ToInt32(c);
						string text = $"\\U{num2:X4}";
						for (int j = 0; j < text.Length; j++)
						{
							k_WorkingCharacterBuffer[num] = text[j];
							num++;
						}
					}
					else if (c == '"' || c == '\\')
					{
						k_WorkingCharacterBuffer[num] = '\\';
						k_WorkingCharacterBuffer[num + 1] = c;
						num += 2;
					}
					else
					{
						k_WorkingCharacterBuffer[num] = value[i];
						num++;
					}
					if (num >= k_WorkingCharacterBuffer.Length)
					{
						Debug.LogWarning("String value for field " + name + " is too long, it will not be recorded.\nValue:\n" + value.Substring(0, 128) + "...");
						break;
					}
				}
				if (num < k_WorkingCharacterBuffer.Length)
				{
					WriteName(name);
					WriteByte(in k_Quote);
					int bytes = Encoding.UTF8.GetBytes(k_WorkingCharacterBuffer, 0, num, k_WorkingBuffer, 0);
					m_Buffer.Write(k_WorkingBuffer, 0, bytes);
					WriteBytes(in k_QuoteComma);
				}
			}
			else
			{
				Debug.LogWarning("String value for field \"" + name + "\" is too long, it will not be recorded.\nValue:\n" + value.Substring(0, 128) + "...");
			}
		}

		public void PushInt64(long val, string name = null)
		{
			WriteName(name);
			WriteString(val.ToString());
			WriteBytes(in k_Comma);
		}

		public void PushInt(int val, string name = null)
		{
			PushInt64(val, name);
		}

		public void PushBool(bool val, string name = null)
		{
			WriteName(name);
			if (val)
			{
				WriteBytes(in k_True);
			}
			else
			{
				WriteBytes(in k_False);
			}
			WriteBytes(in k_Comma);
		}

		public void PushTimestamp(DateTime val, string name)
		{
			WriteName(name);
			WriteByte(in k_Quote);
			WriteString(SerializeDateTime(val));
			WriteBytes(in k_QuoteComma);
		}

		[Obsolete("This mechanism is no longer supported and will be removed in a future version. Use the new Core IAnalyticsStandardEventComponent API instead.")]
		public void PushEvent(Event evt)
		{
			DateTime datetime = m_SystemCalls.Now();
			PushStartEvent(evt.Name, datetime, evt.Version, addPlayerIdsToEventBody: false);
			foreach (KeyValuePair<string, object> datum in evt.Parameters.Data)
			{
				if (datum.Value is float val)
				{
					PushFloat(val, datum.Key);
				}
				else if (datum.Value is double val2)
				{
					PushDouble(val2, datum.Key);
				}
				else if (datum.Value is string value)
				{
					PushString(value, datum.Key);
				}
				else if (datum.Value is int val3)
				{
					PushInt(val3, datum.Key);
				}
				else if (datum.Value is long val4)
				{
					PushInt64(val4, datum.Key);
				}
				else if (datum.Value is bool val5)
				{
					PushBool(val5, datum.Key);
				}
			}
			PushEndEvent();
		}

		public byte[] Serialize()
		{
			if (m_EventEnds.Count > 0)
			{
				long position = m_Buffer.Position;
				int num = m_EventEnds[0];
				for (int i = 0; i < m_EventEnds.Count && (long)m_EventEnds[i] < 4194304L; i++)
				{
					num = m_EventEnds[i];
				}
				byte[] array = new byte[num + 1];
				m_Buffer.Position = 0L;
				m_Buffer.Read(array, 0, num);
				byte[] bytes = Encoding.UTF8.GetBytes("]}");
				array[num - 1] = bytes[0];
				array[num] = bytes[1];
				m_Buffer.Position = position;
				return array;
			}
			return null;
		}

		public void ClearBuffer()
		{
			m_Buffer.SetLength(0L);
			m_Buffer.Position = 0L;
			WriteBytes(in k_BufferHeader);
			m_EventEnds.Clear();
		}

		public void ClearBuffer(long upTo)
		{
			MemoryStream buffer = m_Buffer;
			m_Buffer = m_SpareBuffer;
			m_SpareBuffer = buffer;
			int num = 0;
			for (int i = 0; i < m_EventEnds.Count; i++)
			{
				m_EventEnds[i] = m_EventEnds[i] - (int)upTo + k_BufferHeader.Length;
				if (m_EventEnds[i] <= k_BufferHeader.Length)
				{
					num = i;
				}
			}
			m_EventEnds.RemoveRange(0, num + 1);
			m_Buffer.SetLength(0L);
			m_Buffer.Position = 0L;
			WriteBytes(in k_BufferHeader);
			m_SpareBuffer.Position = upTo;
			for (long num2 = upTo; num2 < m_SpareBuffer.Length; num2++)
			{
				byte value = (byte)m_SpareBuffer.ReadByte();
				m_Buffer.WriteByte(value);
			}
			m_SpareBuffer.SetLength(0L);
			m_SpareBuffer.Position = 0L;
		}

		public void FlushToDisk()
		{
			m_DiskCache.Write(m_EventEnds, m_Buffer);
		}

		public void ClearDiskCache()
		{
			m_DiskCache.Clear();
		}

		public void LoadFromDisk()
		{
			if (!m_DiskCache.Read(m_EventEnds, m_Buffer))
			{
				ClearBuffer();
			}
		}

		internal static string SerializeDateTime(DateTime dateTime)
		{
			return dateTime.ToString("yyyy-MM-dd HH:mm:ss.fff zzz", CultureInfo.InvariantCulture);
		}
	}
}
