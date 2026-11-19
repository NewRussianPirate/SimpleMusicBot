using Microsoft.Extensions.Configuration;

namespace MusicBotApplicationBuilder.Settings
{
	public sealed class MusicBotSettings
	{
		[ConfigurationKeyName("ffmpeg_path")]
		public string FFmpegPath { get; set; }

		[ConfigurationKeyName("music_directories")]
		public string[]? MusicDirectories { get; init; }

		[ConfigurationKeyName("music_file_extensions")]
		public string[]? MusicFileExtensions { get; set; }
	}
}
