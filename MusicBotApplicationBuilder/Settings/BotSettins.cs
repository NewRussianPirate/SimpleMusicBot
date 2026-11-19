using Microsoft.Extensions.Configuration;

namespace MusicBotApplicationBuilder.Settings
{
	public sealed class BotSettings
	{
		[ConfigurationKeyName("token")]
		public string Token { get; init; }

		[ConfigurationKeyName("provide_external_lib_logging")]
		public bool ProvideExternalLibLogging { get; init; }

		[ConfigurationKeyName("enable_libdave_logs")]
		public bool EnableLibDaveLogging { get; init; }
	}
}
