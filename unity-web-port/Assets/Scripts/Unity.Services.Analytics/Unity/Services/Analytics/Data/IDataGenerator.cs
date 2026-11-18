using System;
using Unity.Services.Analytics.Internal;

namespace Unity.Services.Analytics.Data
{
	internal interface IDataGenerator
	{
		void SetBuffer(IBuffer buffer);

		void GameRunning(DateTime datetime, StdCommonParams commonParams, string callingMethodIdentifier);

		void SdkStartup(DateTime datetime, StdCommonParams commonParams, string callingMethodIdentifier);

		void NewPlayer(DateTime datetime, StdCommonParams commonParams, string callingMethodIdentifier, string deviceModel);

		void GameStarted(DateTime datetime, StdCommonParams commonParams, string callingMethodIdentifier, string idLocalProject, string osVersion, bool isTiny, bool debugDevice, string userLocale);

		void GameEnded(DateTime datetime, StdCommonParams commonParams, string callingMethodIdentifier, DataGenerator.SessionEndState quitState);

		void AdImpression(DateTime datetime, StdCommonParams commonParams, string callingMethodIdentifier, AdImpressionParameters adImpressionParameters);

		void Transaction(DateTime datetime, StdCommonParams commonParams, string callingMethodIdentifier, TransactionParameters transactionParameters);

		void TransactionFailed(DateTime datetime, StdCommonParams commonParams, string callingMethodIdentifier, TransactionFailedParameters transactionParameters);

		void ClientDevice(DateTime datetime, StdCommonParams commonParams, string callingMethodIdentifier, string cpuType, string gpuType, long cpuCores, long ramTotal, long screenWidth, long screenHeight, long screenDPI);

		void AcquisitionSource(DateTime datetime, StdCommonParams commonParams, string callingMethodIdentifier, AcquisitionSourceParameters acquisitionSourceParameters);
	}
}
