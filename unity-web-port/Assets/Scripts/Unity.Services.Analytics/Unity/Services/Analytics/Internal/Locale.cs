using System.Globalization;

namespace Unity.Services.Analytics.Internal
{
	internal static class Locale
	{
		internal static string CurrentLanguageCode()
		{
			return CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
		}

		public static string AnalyticsRegionLanguageCode()
		{
			return CurrentLanguageCode() + "_ZZ";
		}
	}
}
