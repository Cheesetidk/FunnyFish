using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Analytics.Data;
using Unity.Services.Analytics.Internal;
using Unity.Services.Analytics.Internal.Platform;
using Unity.Services.Analytics.Platform;
using Unity.Services.Authentication.Internal;
using Unity.Services.Core.Configuration.Internal;
using Unity.Services.Core.Device.Internal;
using UnityEngine;

namespace Unity.Services.Analytics
{
	internal class AnalyticsServiceInstance : IAnalyticsService, IUnstructuredEventRecorder, IBufferIds
	{
		internal enum ConsentFlow
		{
			Neither = 0,
			Old = 1,
			New = 2
		}

		private const string k_ForgetCallingId = "com.unity.services.analytics.Events.OptOut";

		private const string m_StartUpCallingId = "com.unity.services.analytics.Events.Startup";

		private readonly TimeSpan k_BackgroundSessionRefreshPeriod = TimeSpan.FromMinutes(5.0);

		private readonly StdCommonParams m_CommonParams;

		private readonly IPlayerId m_PlayerId;

		private readonly IInstallationId m_InstallId;

		private readonly IDataGenerator m_DataGenerator;

		private readonly ICoreStatsHelper m_CoreStatsHelper;

		private readonly IConsentTracker m_ConsentTracker;

		private readonly IDispatcher m_DataDispatcher;

		private readonly IAnalyticsForgetter m_AnalyticsForgetter;

		private readonly IExternalUserId m_CustomUserId;

		private readonly IAnalyticsServiceSystemCalls m_SystemCalls;

		private readonly IAnalyticsContainer m_Container;

		internal IBuffer m_DataBuffer;

		private int m_BufferLengthAtLastGameRunning;

		private DateTime m_ApplicationPauseTime;

		private bool m_IsActive;

		private ConsentFlow m_ConsentFlow;

		private bool m_StartUpEventsRecorded;

		private readonly TransactionCurrencyConverter converter = new TransactionCurrencyConverter();

		public string PrivacyUrl => "https://unity3d.com/legal/privacy-policy";

		internal string CustomAnalyticsId => m_CustomUserId.UserId;

		public string SessionID { get; private set; }

		internal bool Active
		{
			get
			{
				return m_IsActive;
			}
			set
			{
				m_IsActive = value;
			}
		}

		internal ConsentFlow SelectedConsentFlow
		{
			get
			{
				return m_ConsentFlow;
			}
			set
			{
				m_ConsentFlow = value;
			}
		}

		public string UserId => GetAnalyticsUserID();

		public string InstallId => m_InstallId.GetOrCreateIdentifier();

		public string PlayerId => m_PlayerId?.PlayerId;

		public string SessionId => SessionID;

		internal int AutoflushPeriodMultiplier => Mathf.Clamp(1 + m_DataDispatcher.ConsecutiveFailedUploadCount, 1, 8);

		public async Task<List<string>> CheckForRequiredConsents()
		{
			if (m_ConsentFlow == ConsentFlow.New)
			{
				throw new NotSupportedException("The CheckForRequiredConsents method cannot be used under the new consent flow.");
			}
			m_ConsentFlow = ConsentFlow.Old;
			await InitializeUser();
			GeoIPResponse geoIPResponse = await m_ConsentTracker.CheckGeoIP();
			if (geoIPResponse.identifier == Consent.None)
			{
				Activate();
				return new List<string>();
			}
			if (m_ConsentTracker.IsConsentDenied())
			{
				return new List<string>();
			}
			if (!m_ConsentTracker.IsConsentGiven())
			{
				return new List<string> { geoIPResponse.identifier };
			}
			Activate();
			return new List<string>();
		}

		public void ProvideOptInConsent(string identifier, bool consent)
		{
			if (m_ConsentFlow == ConsentFlow.New)
			{
				throw new NotSupportedException("The ProvideOptInConsent method cannot be used under the new consent flow.");
			}
			m_ConsentFlow = ConsentFlow.Old;
			m_CoreStatsHelper.SetCoreStatsConsent(consent);
			if (!m_ConsentTracker.IsGeoIpChecked())
			{
				throw new ConsentCheckException(ConsentCheckExceptionReason.ConsentFlowNotKnown, 0, "The required consent flow cannot be determined. Make sure CheckForRequiredConsents() method was successfully called.", null);
			}
			if (!consent && m_ConsentTracker.IsConsentGiven(identifier))
			{
				m_ConsentTracker.BeginOptOutProcess(identifier);
				RevokeWithForgetEvent();
				return;
			}
			m_ConsentTracker.SetUserConsentStatus(identifier, consent);
			if (consent)
			{
				Activate();
			}
			else
			{
				Deactivate();
			}
		}

		public void OptOut()
		{
			if (m_ConsentFlow == ConsentFlow.New)
			{
				throw new NotSupportedException("The OptOut() method cannot be used under the new consent flow. Please see the migration guide for more information: https://docs.unity.com/analytics/en/manual/AnalyticsSDK5MigrationGuide");
			}
			Debug.Log(m_ConsentTracker.IsConsentDenied() ? "This user has opted out. Any cached events have been discarded and no more will be collected." : "This user has opted out and is in the process of being forgotten...");
			if (m_ConsentTracker.IsConsentGiven())
			{
				m_ConsentTracker.BeginOptOutProcess();
				RevokeWithForgetEvent();
			}
			else if (m_ConsentTracker.IsOptingOutInProgress())
			{
				RevokeWithForgetEvent();
			}
			else
			{
				Deactivate();
				m_ConsentTracker.SetDenyConsentToAll();
				m_CoreStatsHelper.SetCoreStatsConsent(userProvidedConsent: false);
			}
		}

		internal void RevokeWithForgetEvent()
		{
			m_AnalyticsForgetter.AttemptToForget(UserId, InstallId, PlayerId, BufferX.SerializeDateTime(DateTime.Now), "com.unity.services.analytics.Events.OptOut", OldForgetMeEventUploaded);
			Deactivate();
		}

		internal void OldForgetMeEventUploaded()
		{
			m_ConsentTracker.FinishOptOutProcess();
			if (!m_IsActive)
			{
				m_Container.Disable();
			}
		}

		internal AnalyticsServiceInstance(IDataGenerator dataGenerator, IBuffer realBuffer, ICoreStatsHelper coreStatsHelper, IConsentTracker consentTracker, IDispatcher dispatcher, IAnalyticsForgetter forgetter, IInstallationId installId, IPlayerId playerId, string environment, IExternalUserId customAnalyticsId, IAnalyticsServiceSystemCalls systemCalls, IAnalyticsContainer container)
		{
			m_CustomUserId = customAnalyticsId;
			m_DataGenerator = dataGenerator;
			m_SystemCalls = systemCalls;
			m_CoreStatsHelper = coreStatsHelper;
			m_ConsentTracker = consentTracker;
			m_DataDispatcher = dispatcher;
			m_Container = container;
			m_DataBuffer = realBuffer;
			m_DataDispatcher.SetBuffer(realBuffer);
			m_DataGenerator.SetBuffer(realBuffer);
			m_IsActive = false;
			m_AnalyticsForgetter = forgetter;
			m_CommonParams = new StdCommonParams
			{
				ClientVersion = Application.version,
				ProjectID = Application.cloudProjectId,
				GameBundleID = Application.identifier,
				Platform = Runtime.Name(),
				BuildGuuid = Application.buildGUID,
				Idfv = SystemInfo.deviceUniqueIdentifier
			};
			m_InstallId = installId;
			m_PlayerId = playerId;
			RefreshSessionID();
		}

		internal void ResumeDataDeletionIfNecessary()
		{
			if (m_AnalyticsForgetter.DeletionInProgress)
			{
				DeactivateWithDataDeletionRequest();
			}
		}

		private async Task InitializeUser()
		{
			SetVariableCommonParams();
			try
			{
				await m_ConsentTracker.CheckGeoIP();
				if (m_ConsentTracker.IsGeoIpChecked() && (m_ConsentTracker.IsConsentDenied() || m_ConsentTracker.IsOptingOutInProgress()))
				{
					OptOut();
				}
			}
			catch (ConsentCheckException)
			{
			}
		}

		public void StartDataCollection()
		{
			if (m_ConsentFlow == ConsentFlow.Neither || m_ConsentFlow == ConsentFlow.New)
			{
				m_ConsentFlow = ConsentFlow.New;
				if (!m_IsActive)
				{
					m_AnalyticsForgetter.ResetDataDeletionStatus();
					m_CoreStatsHelper.SetCoreStatsConsent(userProvidedConsent: true);
					Activate();
				}
			}
			else if (m_ConsentFlow == ConsentFlow.Old)
			{
				throw new NotSupportedException("The OptIn method cannot be used under the old consent flow.");
			}
		}

		private void Activate()
		{
			if (!m_IsActive)
			{
				m_IsActive = true;
				m_Container.Enable();
				m_DataBuffer.LoadFromDisk();
				RecordStartupEvents();
				Flush();
			}
		}

		public void StopDataCollection()
		{
			if (m_ConsentFlow == ConsentFlow.New)
			{
				if (m_IsActive)
				{
					m_DataDispatcher.Flush();
					Deactivate();
				}
				return;
			}
			if (m_ConsentFlow == ConsentFlow.Old)
			{
				throw new NotSupportedException("The StopDataCollection() method cannot be used under the old consent flow. Please see the migration guide for more information: https://docs.unity.com/analytics/en/manual/AnalyticsSDK5MigrationGuide");
			}
			throw new NotSupportedException("The StopDataCollection() method cannot be used before StartDataCollection() has been called.");
		}

		internal void DeactivateWithDataDeletionRequest()
		{
			m_DataBuffer.ClearBuffer();
			m_DataBuffer.ClearDiskCache();
			m_Container.Enable();
			m_AnalyticsForgetter.AttemptToForget(UserId, InstallId, PlayerId, BufferX.SerializeDateTime(DateTime.Now), "com.unity.services.analytics.Events.OptOut", DataDeletionCompleted);
			Deactivate();
		}

		private void DataDeletionCompleted()
		{
			if (!m_IsActive)
			{
				m_Container.Disable();
			}
		}

		private void Deactivate()
		{
			if (m_IsActive)
			{
				m_IsActive = false;
				if ((m_ConsentFlow == ConsentFlow.New && !m_AnalyticsForgetter.DeletionInProgress) || (m_ConsentFlow == ConsentFlow.Old && !m_ConsentTracker.IsOptingOutInProgress()))
				{
					m_Container.Disable();
				}
			}
			m_CoreStatsHelper.SetCoreStatsConsent(userProvidedConsent: false);
		}

		private void RecordStartupEvents()
		{
			if (!m_StartUpEventsRecorded)
			{
				m_StartUpEventsRecorded = true;
				m_DataGenerator.SdkStartup(DateTime.Now, m_CommonParams, "com.unity.services.analytics.Events.Startup");
				m_DataGenerator.ClientDevice(DateTime.Now, m_CommonParams, "com.unity.services.analytics.Events.Startup", SystemInfo.processorType, SystemInfo.graphicsDeviceName, SystemInfo.processorCount, SystemInfo.systemMemorySize, Screen.width, Screen.height, (int)Screen.dpi);
				bool isTiny = false;
				m_DataGenerator.GameStarted(DateTime.Now, m_CommonParams, "com.unity.services.analytics.Events.Startup", Application.buildGUID, SystemInfo.operatingSystem, isTiny, DebugDevice.IsDebugDevice(), Locale.AnalyticsRegionLanguageCode());
				if (m_InstallId != null && new InternalNewPlayerHelper(m_InstallId).IsNewPlayer())
				{
					m_DataGenerator.NewPlayer(DateTime.Now, m_CommonParams, "com.unity.services.analytics.Events.Startup", SystemInfo.deviceModel);
				}
			}
		}

		public string GetAnalyticsUserID()
		{
			if (string.IsNullOrEmpty(CustomAnalyticsId))
			{
				return m_InstallId.GetOrCreateIdentifier();
			}
			return CustomAnalyticsId;
		}

		internal void ApplicationPaused(bool paused)
		{
			if (paused)
			{
				m_ApplicationPauseTime = m_SystemCalls.UtcNow;
			}
			else if (m_SystemCalls.UtcNow > m_ApplicationPauseTime + k_BackgroundSessionRefreshPeriod)
			{
				RefreshSessionID();
			}
		}

		internal void RefreshSessionID()
		{
			SessionID = Guid.NewGuid().ToString();
		}

		public void Flush()
		{
			if (m_IsActive)
			{
				switch (m_ConsentFlow)
				{
				case ConsentFlow.Old:
					if (m_ConsentTracker.IsGeoIpChecked() && m_ConsentTracker.IsConsentGiven())
					{
						m_DataDispatcher.Flush();
					}
					else
					{
						Debug.LogWarning("Required consent wasn't checked and given when trying to dispatch events, the events cannot be sent.");
					}
					if (m_ConsentTracker.IsOptingOutInProgress())
					{
						m_AnalyticsForgetter.AttemptToForget(UserId, InstallId, PlayerId, BufferX.SerializeDateTime(DateTime.Now), "com.unity.services.analytics.Events.OptOut", OldForgetMeEventUploaded);
					}
					break;
				case ConsentFlow.New:
					m_DataDispatcher.Flush();
					break;
				}
			}
			else if (m_AnalyticsForgetter.DeletionInProgress)
			{
				DeactivateWithDataDeletionRequest();
			}
		}

		public void RequestDataDeletion()
		{
			DeactivateWithDataDeletionRequest();
		}

		public void RecordInternalEvent(Unity.Services.Analytics.Internal.Event eventToRecord)
		{
			if (m_IsActive)
			{
				m_DataBuffer.PushEvent(eventToRecord);
			}
		}

		internal void ApplicationQuit()
		{
			if (m_IsActive)
			{
				m_DataGenerator.GameEnded(DateTime.Now, m_CommonParams, "com.unity.services.analytics.Events.Shutdown", DataGenerator.SessionEndState.QUIT);
				m_DataBuffer.FlushToDisk();
				Flush();
			}
		}

		internal void RecordGameRunningIfNecessary()
		{
			if (m_IsActive)
			{
				if (m_DataBuffer.Length == 0 || m_DataBuffer.Length == m_BufferLengthAtLastGameRunning)
				{
					SetVariableCommonParams();
					m_DataGenerator.GameRunning(DateTime.Now, m_CommonParams, "com.unity.services.analytics.AnalyticsServiceInstance.RecordGameRunningIfNecessary");
					m_BufferLengthAtLastGameRunning = m_DataBuffer.Length;
				}
				else
				{
					m_BufferLengthAtLastGameRunning = m_DataBuffer.Length;
				}
			}
		}

		private void SetVariableCommonParams()
		{
			m_CommonParams.DeviceVolume = DeviceVolumeProvider.GetDeviceVolume();
			m_CommonParams.BatteryLoad = SystemInfo.batteryLevel;
			m_CommonParams.UasUserID = m_PlayerId?.PlayerId;
		}

		public async Task SetAnalyticsEnabled(bool enabled)
		{
			if (enabled && !m_IsActive)
			{
				Activate();
			}
			else if (!enabled && m_IsActive)
			{
				Deactivate();
			}
			await Task.CompletedTask;
		}

		public void AcquisitionSource(AcquisitionSourceParameters acquisitionSourceParameters)
		{
			if (m_IsActive)
			{
				if (string.IsNullOrEmpty(acquisitionSourceParameters.Channel))
				{
					Debug.LogError("Required to have a value for channel");
				}
				if (string.IsNullOrEmpty(acquisitionSourceParameters.CampaignId))
				{
					Debug.LogError("Required to have a value for campaignId");
				}
				if (string.IsNullOrEmpty(acquisitionSourceParameters.CreativeId))
				{
					Debug.LogError("Required to have a value for creativeId");
				}
				if (string.IsNullOrEmpty(acquisitionSourceParameters.CampaignName))
				{
					Debug.LogError("Required to have a value for campaignName");
				}
				if (string.IsNullOrEmpty(acquisitionSourceParameters.Provider))
				{
					Debug.LogError("Required to have a value for provider");
				}
				m_DataGenerator.AcquisitionSource(DateTime.Now, m_CommonParams, "com.unity.services.analytics.events.acquisitionSource", acquisitionSourceParameters);
			}
		}

		public void AdImpression(AdImpressionParameters adImpressionParameters)
		{
			if (m_IsActive)
			{
				if (string.IsNullOrEmpty(adImpressionParameters.PlacementID))
				{
					Debug.LogError("Required to have a value for placementID.");
				}
				if (string.IsNullOrEmpty(adImpressionParameters.PlacementName))
				{
					Debug.LogError("Required to have a value for placementName.");
				}
				m_DataGenerator.AdImpression(DateTime.Now, m_CommonParams, "com.unity.services.analytics.events.adimpression", adImpressionParameters);
			}
		}

		public void CustomData(string eventName)
		{
			CustomData(eventName, null);
		}

		public void CustomData(string eventName, IDictionary<string, object> eventParams)
		{
			CustomData(eventName, eventParams, null, includeCommonParams: false, includePlayerIds: false, "AnalyticsServiceInstance.CustomData");
		}

		public void CustomData(string eventName, IDictionary<string, object> eventParams, int? eventVersion, bool includeCommonParams, bool includePlayerIds, string callingMethodIdentifier)
		{
			if (!m_IsActive)
			{
				return;
			}
			m_DataBuffer.PushStartEvent(eventName, DateTime.Now, eventVersion, includePlayerIds);
			if (includeCommonParams)
			{
				m_CommonParams.SerializeCommonEventParams(ref m_DataBuffer, callingMethodIdentifier);
			}
			if (eventParams != null)
			{
				foreach (KeyValuePair<string, object> eventParam in eventParams)
				{
					SerializeObject(eventName, eventParam.Key, eventParam.Value);
				}
			}
			m_DataBuffer.PushEndEvent();
		}

		private void SerializeObject(string eventName, string key, object value)
		{
			if (value == null)
			{
				Debug.LogWarning("Value for key " + key + " was null, it will not be included in event " + eventName + ".");
				return;
			}
			Type type = value.GetType();
			if (type == typeof(string))
			{
				m_DataBuffer.PushString((string)value, key);
			}
			else if (type == typeof(int))
			{
				m_DataBuffer.PushInt((int)value, key);
			}
			else if (type == typeof(long))
			{
				m_DataBuffer.PushInt64((long)value, key);
			}
			else if (type == typeof(float))
			{
				m_DataBuffer.PushFloat((float)value, key);
			}
			else if (type == typeof(double))
			{
				m_DataBuffer.PushDouble((double)value, key);
			}
			else if (type == typeof(bool))
			{
				m_DataBuffer.PushBool((bool)value, key);
			}
			else if (type == typeof(DateTime))
			{
				m_DataBuffer.PushTimestamp((DateTime)value, key);
			}
			else if (value is Enum obj)
			{
				m_DataBuffer.PushString(obj.ToString(), key);
			}
			else if (value is IDictionary<string, object> dictionary)
			{
				m_DataBuffer.PushObjectStart(key);
				foreach (KeyValuePair<string, object> item in dictionary)
				{
					SerializeObject(eventName, item.Key, item.Value);
				}
				m_DataBuffer.PushObjectEnd();
			}
			else if (value is IList<object> list)
			{
				if (list.Count > 0)
				{
					m_DataBuffer.PushArrayStart(key);
					for (int i = 0; i < list.Count; i++)
					{
						SerializeObject(eventName, null, list[i]);
					}
					m_DataBuffer.PushArrayEnd();
				}
			}
			else
			{
				Debug.LogError("Unknown type found for key " + key + ", this value will not be included in event " + eventName + ".");
			}
		}

		public void Transaction(TransactionParameters transactionParameters)
		{
			if (m_IsActive)
			{
				if (string.IsNullOrEmpty(transactionParameters.TransactionName))
				{
					Debug.LogError("Required to have a value for transactionName");
				}
				if (transactionParameters.TransactionType.Equals(TransactionType.INVALID))
				{
					Debug.LogError("Required to have a value for transactionType");
				}
				if (string.IsNullOrEmpty(transactionParameters.PaymentCountry))
				{
					transactionParameters.PaymentCountry = UserCountry.Name();
				}
				m_DataGenerator.Transaction(DateTime.Now, m_CommonParams, "com.unity.services.analytics.events.transaction", transactionParameters);
			}
		}

		public long ConvertCurrencyToMinorUnits(string currencyCode, double value)
		{
			return converter.Convert(currencyCode, value);
		}

		public void TransactionFailed(TransactionFailedParameters parameters)
		{
			if (m_IsActive)
			{
				if (string.IsNullOrEmpty(parameters.TransactionName))
				{
					Debug.LogError("Required to have a value for transactionName");
				}
				if (parameters.TransactionType.Equals(TransactionType.INVALID))
				{
					Debug.LogError("Required to have a value for transactionType");
				}
				if (string.IsNullOrEmpty(parameters.FailureReason))
				{
					Debug.LogError("Required to have a failure reason in transactionFailed event");
				}
				if (string.IsNullOrEmpty(parameters.PaymentCountry))
				{
					parameters.PaymentCountry = UserCountry.Name();
				}
				m_DataGenerator.TransactionFailed(DateTime.Now, m_CommonParams, "com.unity.services.analytics.events.TransactionFailed", parameters);
			}
		}
	}
}
