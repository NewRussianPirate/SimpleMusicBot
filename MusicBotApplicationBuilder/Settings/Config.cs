using Microsoft.Extensions.Configuration;

namespace MusicBotApplicationBuilder.Settings
{
	public class Config
	{
		[ConfigurationKeyName("discord_bot")]
		public BotSettings DiscordBot { get; init; }

		[ConfigurationKeyName("music_bot")]
		public MusicBotSettings MusicBot { get; init; }

		[ConfigurationKeyName("yt-dlp")]
		public YtDlpSettings YtDlp { get; init; }
	}
}
