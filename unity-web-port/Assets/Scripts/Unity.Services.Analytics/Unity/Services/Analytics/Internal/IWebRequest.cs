using UnityEngine.Networking;

namespace Unity.Services.Analytics.Internal
{
	internal interface IWebRequest
	{
		UploadHandler uploadHandler { get; set; }

		bool IsNetworkError { get; }

		UnityWebRequestAsyncOperation SendWebRequest();

		void SetRequestHeader(string key, string value);

		void Dispose();
	}
}
