using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Unity.Services.Analytics.Internal
{
	internal class ConsentTracker : IConsentTracker
	{
		private readonly IGeoAPI m_GeoAPI;

		private readonly ICoreStatsHelper m_CoreStatsHelper;

		internal GeoIPResponse response;

		internal const string optInPiplConsentStatusPrefKey = "unity.services.analytics.pipl_consent_status";

		internal const string optOutConsentStatusPrefKey = "unity.services.analytics.consent_status";

		internal ConsentStatus optInPiplConsentStatus { get; set; }

		internal ConsentStatus optOutConsentStatus { get; set; }

		private Dictionary<string, string> piplHeaders => new Dictionary<string, string>
		{
			{ "PIPL_EXPORT", "true" },
			{ "PIPL_CONSENT", "true" }
		};

		public Dictionary<string, string> requiredHeaders
		{
			get
			{
				if (!(response.identifier == Consent.Pipl))
				{
					return new Dictionary<string, string>();
				}
				return piplHeaders;
			}
		}

		public ConsentTracker(ICoreStatsHelper coreStatsHelper)
			: this(new GeoAPI(), coreStatsHelper)
		{
		}

		internal ConsentTracker(IGeoAPI geoApi, ICoreStatsHelper coreStatsHelper)
		{
			m_GeoAPI = geoApi ?? new GeoAPI();
			m_CoreStatsHelper = coreStatsHelper;
			optOutConsentStatus = ConsentStatus.Unknown;
			optInPiplConsentStatus = ConsentStatus.Unknown;
			ReadOptInPiplConsentStatus();
			ReadOptOutConsentStatus();
			m_CoreStatsHelper.SetCoreStatsConsent(userProvidedConsent: false);
		}

		public async Task<GeoIPResponse> CheckGeoIP()
		{
			try
			{
				if (IsGeoIpChecked())
				{
					return response;
				}
				GeoIPResponse geoIPResponse = (response = await GetGeoIPResponse());
				if (optInPiplConsentStatus == ConsentStatus.Unknown || optInPiplConsentStatus == ConsentStatus.NotRequired || optInPiplConsentStatus == ConsentStatus.RequiredButUnchecked)
				{
					optInPiplConsentStatus = ((geoIPResponse.identifier == Consent.Pipl) ? ConsentStatus.RequiredButUnchecked : ConsentStatus.NotRequired);
					PlayerPrefs.SetInt("unity.services.analytics.pipl_consent_status", (int)optInPiplConsentStatus);
					PlayerPrefs.Save();
				}
				m_CoreStatsHelper.SetCoreStatsConsent(IsConsentGiven());
				return geoIPResponse;
			}
			catch (ConsentCheckException ex)
			{
				throw ex;
			}
		}

		public void SetUserConsentStatus(string identifier, bool consentGiven)
		{
			ValidateConsentFlow(identifier);
			if (identifier == Consent.Pipl)
			{
				SetOptInPiplConsentStatus(consentGiven);
				return;
			}
			optOutConsentStatus = ((!consentGiven) ? ConsentStatus.OptedOut : ConsentStatus.Unknown);
			PlayerPrefs.SetInt("unity.services.analytics.consent_status", (int)optOutConsentStatus);
			PlayerPrefs.Save();
		}

		public bool IsGeoIpChecked()
		{
			return response != null;
		}

		public bool IsConsentGiven()
		{
			ValidateConsentWasChecked();
			return IsConsentGiven(response.identifier);
		}

		public bool IsConsentGiven(string identifier)
		{
			if (identifier == Consent.Pipl)
			{
				return optInPiplConsentStatus == ConsentStatus.ConsentGiven;
			}
			return optOutConsentStatus == ConsentStatus.Unknown;
		}

		public bool IsConsentDenied()
		{
			ValidateConsentWasChecked();
			if (response.identifier == Consent.Pipl)
			{
				if (optInPiplConsentStatus != ConsentStatus.ConsentDenied)
				{
					return optInPiplConsentStatus == ConsentStatus.OptedOut;
				}
				return true;
			}
			return optOutConsentStatus == ConsentStatus.OptedOut;
		}

		public bool IsOptingOutInProgress()
		{
			ValidateConsentWasChecked();
			if (!(response.identifier == Consent.Pipl))
			{
				return optOutConsentStatus == ConsentStatus.Forgetting;
			}
			return optInPiplConsentStatus == ConsentStatus.Forgetting;
		}

		public void BeginOptOutProcess(string identifier)
		{
			ValidateConsentWasChecked();
			ValidateConsentFlow(identifier);
			if (identifier == Consent.Pipl && optInPiplConsentStatus == ConsentStatus.ConsentGiven)
			{
				optInPiplConsentStatus = ConsentStatus.Forgetting;
				PlayerPrefs.SetInt("unity.services.analytics.pipl_consent_status", (int)optInPiplConsentStatus);
				PlayerPrefs.Save();
			}
			else if (identifier != Consent.Pipl && optOutConsentStatus == ConsentStatus.Unknown)
			{
				optOutConsentStatus = ConsentStatus.Forgetting;
				PlayerPrefs.SetInt("unity.services.analytics.consent_status", (int)optOutConsentStatus);
				PlayerPrefs.Save();
			}
		}

		public void BeginOptOutProcess()
		{
			if (optInPiplConsentStatus == ConsentStatus.ConsentGiven)
			{
				optInPiplConsentStatus = ConsentStatus.Forgetting;
				PlayerPrefs.SetInt("unity.services.analytics.pipl_consent_status", (int)optInPiplConsentStatus);
				PlayerPrefs.Save();
			}
			if (optOutConsentStatus == ConsentStatus.Unknown)
			{
				optOutConsentStatus = ConsentStatus.Forgetting;
				PlayerPrefs.SetInt("unity.services.analytics.consent_status", (int)optOutConsentStatus);
				PlayerPrefs.Save();
			}
		}

		public void FinishOptOutProcess()
		{
			if (optInPiplConsentStatus == ConsentStatus.Forgetting)
			{
				optInPiplConsentStatus = ConsentStatus.OptedOut;
				PlayerPrefs.SetInt("unity.services.analytics.pipl_consent_status", (int)optInPiplConsentStatus);
				PlayerPrefs.Save();
			}
			if (optOutConsentStatus == ConsentStatus.Forgetting)
			{
				optOutConsentStatus = ConsentStatus.OptedOut;
				PlayerPrefs.SetInt("unity.services.analytics.consent_status", (int)optOutConsentStatus);
				PlayerPrefs.Save();
			}
		}

		public void SetDenyConsentToAll()
		{
			optOutConsentStatus = ConsentStatus.OptedOut;
			optInPiplConsentStatus = ((optInPiplConsentStatus == ConsentStatus.Forgetting) ? ConsentStatus.OptedOut : ConsentStatus.ConsentDenied);
			PlayerPrefs.SetInt("unity.services.analytics.pipl_consent_status", (int)optInPiplConsentStatus);
			PlayerPrefs.SetInt("unity.services.analytics.consent_status", (int)optOutConsentStatus);
			PlayerPrefs.Save();
		}

		internal void SetOptInPiplConsentStatus(bool consentGiven)
		{
			optInPiplConsentStatus = (consentGiven ? ConsentStatus.ConsentGiven : ConsentStatus.ConsentDenied);
			PlayerPrefs.SetInt("unity.services.analytics.pipl_consent_status", consentGiven ? 5 : 6);
			PlayerPrefs.Save();
		}

		internal void ReadOptInPiplConsentStatus()
		{
			if (PlayerPrefs.HasKey("unity.services.analytics.pipl_consent_status"))
			{
				optInPiplConsentStatus = (ConsentStatus)PlayerPrefs.GetInt("unity.services.analytics.pipl_consent_status");
			}
		}

		internal void ReadOptOutConsentStatus()
		{
			if (PlayerPrefs.HasKey("unity.services.analytics.consent_status"))
			{
				optOutConsentStatus = (ConsentStatus)PlayerPrefs.GetInt("unity.services.analytics.consent_status");
			}
		}

		internal async Task<GeoIPResponse> GetGeoIPResponse()
		{
			try
			{
				return await m_GeoAPI.MakeRequest();
			}
			catch (ConsentCheckException ex)
			{
				throw ex;
			}
		}

		private void ValidateConsentWasChecked()
		{
			if (!IsGeoIpChecked())
			{
				throw new ConsentCheckException(ConsentCheckExceptionReason.ConsentFlowNotKnown, 0, "The required consent flow cannot be determined. Make sure GeoIP was successfully called.", null);
			}
		}

		private void ValidateConsentFlow(string identifier)
		{
			if ((response.identifier == Consent.Pipl && identifier != response.identifier) || (response.identifier != Consent.Pipl && identifier == Consent.Pipl))
			{
				throw new ConsentCheckException(ConsentCheckExceptionReason.InvalidConsentFlow, 55, "The requested action is unavailable for this legislation. Please check documentation for more details.", null);
			}
		}
	}
}
