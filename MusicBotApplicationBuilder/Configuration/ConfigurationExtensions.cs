using System.IO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MusicBotApplicationBuilder.Settings;
using MusicBotApplicationBuilder.Utility;

namespace MusicBotApplicationBuilder.Configuration
{
	public static class ConfigurationExtensions
	{
		/// <summary>
		/// Add <see cref="BotSettings"/>, <see cref="MusicBotSettings"/>, <see cref="YtDlpSettings"/> options (<see cref="Microsoft.Extensions.Options.IOptions{TOptions}"/>)
		/// to the builder's services.
		/// </summary>
		public static IHostApplicationBuilder AddBotConfigOptions(this IHostApplicationBuilder builder)
		{
			builder.Services.AddOptions<BotSettings>().BindConfiguration("discord_bot").Configure(n =>
			{
				if (string.IsNullOrWhiteSpace(n.Token))
					throw new InvalidDataException("Failed to get bot token from config.");
			});

			builder.Services.AddOptions<MusicBotSettings>().BindConfiguration("music_bot").Configure(n =>
			{
				var ffmpeg = n.FFmpegPath;
				if (string.IsNullOrWhiteSpace(ffmpeg) || ffmpeg.Trim().ToLower() == "path")
				{
					ffmpeg = BinFinder.TryFindInPATH("ffmpeg");
					if (string.IsNullOrEmpty(ffmpeg))
						throw new InvalidDataException("Failed to get ffmpeg path from config and from PATH variable.");
				}
				n.FFmpegPath = ffmpeg;
			});

			builder.Services.AddOptions<YtDlpSettings>().BindConfiguration("yt-dlp").Configure(n =>
			{
				var ytDlp = n.YtDlpPath;
				if (string.IsNullOrWhiteSpace(ytDlp) || ytDlp.Trim().ToLower() == "path")
				{
					ytDlp = BinFinder.TryFindInPATH("yt-dlp");
					if (string.IsNullOrEmpty(ytDlp))
						throw new InvalidDataException("Failed to get yt-dlp path from config and from PATH variable.");
				}
				n.YtDlpPath = ytDlp;
			});

			return builder;
		}
	}
}
