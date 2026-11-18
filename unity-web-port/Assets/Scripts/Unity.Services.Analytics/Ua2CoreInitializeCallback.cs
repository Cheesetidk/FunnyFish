using System.Threading.Tasks;
using Unity.Services.Analytics;
using Unity.Services.Analytics.Data;
using Unity.Services.Analytics.Internal;
using Unity.Services.Authentication.Internal;
using Unity.Services.Core.Analytics.Internal;
using Unity.Services.Core.Configuration.Internal;
using Unity.Services.Core.Device.Internal;
using Unity.Services.Core.Environments.Internal;
using Unity.Services.Core.Internal;
using UnityEngine;

internal class Ua2CoreInitializeCallback : IInitializablePackage
{
	private const string k_CollectUrlPattern = "https://collect.analytics.unity3d.com/api/analytics/collect/v2/projects/{0}/environments/{1}";

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Register()
	{
		CoreRegistry.Instance.RegisterPackage(new Ua2CoreInitializeCallback()).DependsOn<IInstallationId>().DependsOn<ICloudProjectId>()
			.DependsOn<IEnvironments>()
			.DependsOn<IExternalUserId>()
			.DependsOn<IProjectConfiguration>()
			.OptionallyDependsOn<IPlayerId>()
			.ProvidesComponent<IAnalyticsStandardEventComponent>();
	}

	public async Task Initialize(CoreRegistry registry)
	{
		ICloudProjectId serviceComponent = registry.GetServiceComponent<ICloudProjectId>();
		IInstallationId serviceComponent2 = registry.GetServiceComponent<IInstallationId>();
		IPlayerId serviceComponent3 = registry.GetServiceComponent<IPlayerId>();
		IEnvironments serviceComponent4 = registry.GetServiceComponent<IEnvironments>();
		IExternalUserId serviceComponent5 = registry.GetServiceComponent<IExternalUserId>();
		CoreStatsHelper coreStatsHelper = new CoreStatsHelper();
		ConsentTracker consentTracker = new ConsentTracker(coreStatsHelper);
		string arg = serviceComponent?.GetCloudProjectId() ?? Application.cloudProjectId;
		string collectUrl = $"https://collect.analytics.unity3d.com/api/analytics/collect/v2/projects/{arg}/environments/{serviceComponent4.Current.ToLowerInvariant()}";
		BufferX bufferX = new BufferX(new BufferSystemCalls(), new DiskCache(new FileSystemCalls()));
		AnalyticsContainer analyticsContainer = AnalyticsContainer.CreateContainer();
		WebRequestHelper webRequestHelper = new WebRequestHelper();
		Dispatcher dispatcher = new Dispatcher(webRequestHelper, collectUrl);
		AnalyticsService.internalInstance = new AnalyticsServiceInstance(new DataGenerator(), bufferX, coreStatsHelper, consentTracker, dispatcher, new AnalyticsForgetter(collectUrl, new PlayerPrefsPersistence(), webRequestHelper), serviceComponent2, serviceComponent3, serviceComponent4.Current, serviceComponent5, new AnalyticsServiceSystemCalls(), analyticsContainer);
		bufferX.InjectIds(AnalyticsService.internalInstance);
		analyticsContainer.Initialize(AnalyticsService.internalInstance);
		AnalyticsService.internalInstance.ResumeDataDeletionIfNecessary();
		StandardEventServiceComponent component = new StandardEventServiceComponent(registry.GetServiceComponent<IProjectConfiguration>(), AnalyticsService.internalInstance);
		registry.RegisterServiceComponent((IAnalyticsStandardEventComponent)component);
		AnalyticsUserIdServiceComponent component2 = new AnalyticsUserIdServiceComponent(AnalyticsService.internalInstance);
		registry.RegisterServiceComponent((IAnalyticsUserId)component2);
		await Task.CompletedTask;
	}
}
