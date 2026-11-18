using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace Unity.Services.Analytics.Internal
{
	internal class GeoAPI : IGeoAPI
	{
		private class WebRequestTaskWrapper
		{
			private readonly UnityWebRequestAsyncOperation m_AsyncOp;

			public WebRequestTaskWrapper(UnityWebRequest request)
			{
				m_AsyncOp = request.SendWebRequest();
			}

			public TaskAwaiter<UnityWebRequestAsyncOperation> GetAwaiter()
			{
				TaskCompletionSource<UnityWebRequestAsyncOperation> tcs = new TaskCompletionSource<UnityWebRequestAsyncOperation>();
				m_AsyncOp.completed += delegate
				{
					UnityWebRequestAsyncOperation asyncOp = m_AsyncOp;
					tcs.SetResult(asyncOp);
				};
				return tcs.Task.GetAwaiter();
			}
		}

		private readonly string m_PrivacyEndpoint = "https://pls.prd.mz.internal.unity3d.com/api/v1/user-lookup";

		public async Task<GeoIPResponse> MakeRequest()
		{
			UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = await new WebRequestTaskWrapper(new UnityWebRequest(m_PrivacyEndpoint, "GET")
			{
				timeout = 10,
				downloadHandler = new DownloadHandlerBuffer()
			});
			if (unityWebRequestAsyncOperation.webRequest.result == UnityWebRequest.Result.ProtocolError || unityWebRequestAsyncOperation.webRequest.result == UnityWebRequest.Result.ConnectionError)
			{
				throw new ConsentCheckException(ConsentCheckExceptionReason.NoInternetConnection, 1, "The GeoIP request has failed - make sure you're connected to an internet connection and try again.", null);
			}
			try
			{
				return JsonUtility.FromJson<GeoIPResponse>(unityWebRequestAsyncOperation.webRequest.downloadHandler.text) ?? throw new ConsentCheckException(ConsentCheckExceptionReason.Unknown, 0, "The error occurred while performing the privacy GeoIP request. Please try again later.", null);
			}
			catch (Exception)
			{
				throw new ConsentCheckException(ConsentCheckExceptionReason.DeserializationIssue, 0, "The error occurred while deserializing the privacy GeoIP reseponse. Please try again later.", null);
			}
		}
	}
}
