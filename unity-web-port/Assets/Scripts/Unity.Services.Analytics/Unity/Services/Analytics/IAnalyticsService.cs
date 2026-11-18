using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Services.Analytics.Internal;

namespace Unity.Services.Analytics
{
	public interface IAnalyticsService
	{
		string PrivacyUrl { get; }

		string SessionID { get; }

		void Flush();

		void AdImpression(AdImpressionParameters parameters);

		void Transaction(TransactionParameters transactionParameters);

		void TransactionFailed(TransactionFailedParameters parameters);

		void CustomData(string eventName, IDictionary<string, object> eventParams);

		void CustomData(string eventName);

		void StartDataCollection();

		[Obsolete("This method is part of the old consent flow and should no longer be used. For more information, please see the migration guide: https://docs.unity.com/analytics/en/manual/AnalyticsSDK5MigrationGuide")]
		Task<List<string>> CheckForRequiredConsents();

		[Obsolete("This method is part of the old consent flow and should no longer be used. For more information, please see the migration guide: https://docs.unity.com/analytics/en/manual/AnalyticsSDK5MigrationGuide")]
		void ProvideOptInConsent(string identifier, bool consent);

		[Obsolete("This method is part of the old consent flow and should no longer be used. Please use StopDataCollection() and/or RequestDataDeletion() instead as appropriate. For more information, please see the migration guide: https://docs.unity.com/analytics/en/manual/AnalyticsSDK5MigrationGuide")]
		void OptOut();

		void StopDataCollection();

		void RequestDataDeletion();

		[Obsolete("This mechanism is no longer supported and will be removed in a future version. Use the new Core IAnalyticsStandardEventComponent API instead.")]
		void RecordInternalEvent(Event eventToRecord);

		void AcquisitionSource(AcquisitionSourceParameters acquisitionSourceParameters);

		[Obsolete("This method is part of the old consent flow and should no longer be used. For more information, please see the migration guide: https://docs.unity.com/analytics/en/manual/AnalyticsSDK5MigrationGuide")]
		Task SetAnalyticsEnabled(bool enabled);

		long ConvertCurrencyToMinorUnits(string currencyCode, double value);

		string GetAnalyticsUserID();
	}
}
