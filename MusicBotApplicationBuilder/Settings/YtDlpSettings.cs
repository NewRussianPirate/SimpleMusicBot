using Microsoft.Extensions.Configuration;

namespace MusicBotApplicationBuilder.Settings
{
	public class YtDlpSettings
	{
		[ConfigurationKeyName("yt_dlp_path")]
		public string YtDlpPath { get; set; }

		[ConfigurationKeyName("yt_login")]
		public string? YtLogin { get; init; }

		[ConfigurationKeyName("yt_password")]
		public string? YtPassword { get; init; }

		[ConfigurationKeyName("cookies_from_browser")]
		public string? CookiesFromBrowser { get; init; }

		[ConfigurationKeyName("extract_audio")]
		public bool ExtractAudio { get; init; }

		[ConfigurationKeyName("downloader")]
		public string? Downloader { get; init; }

		[ConfigurationKeyName("downloader_args")]
		public string? DownloaderArgs { get; init; }
	}
}
