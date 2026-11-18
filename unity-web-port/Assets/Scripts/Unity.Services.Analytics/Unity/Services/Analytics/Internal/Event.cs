using System;

namespace Unity.Services.Analytics.Internal
{
	[Obsolete("This mechanism is no longer supported and will be removed in a future version. Use the new Core IAnalyticsStandardEventComponent API instead.")]
	public class Event
	{
		public EventData Parameters { get; private set; }

		public string Name { get; private set; }

		public int? Version { get; private set; }

		public Event(string name, int? version)
		{
			Name = name;
			Version = version;
			Parameters = new EventData();
		}
	}
}
