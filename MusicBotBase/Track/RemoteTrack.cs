using System;
using System.IO;
using System.Threading.Tasks;
using BotInterface.SoundPlayer;
using MusicBotBase.Utility;
using MusicBotBase.Utility.YtDlp;

namespace MusicBotBase.Track
{
	public class RemoteTrack : IRemoteTrack
	{
		private readonly string _cachedToString;

		protected readonly IYtDlpProcessFactory _ytDlpProcFactory;

		protected readonly string _ffmpegPath;

		public string Url { get; init; }

		public string Title { get; init; }

		public TimeSpan Duration { get; init; }

		public virtual ValueTask<Stream> OpenAsAnAudioStreamAsync() =>
			new ValueTask<Stream>(Task.Run<Stream>(() => new YtDlpFFmpegStream(_ytDlpProcFactory, _ffmpegPath, Url)));

		public RemoteTrack(string url, string title, TimeSpan duration, IYtDlpProcessFactory ytDlpFactory, string ffmpegPath)
		{
			if (string.IsNullOrEmpty(url) || !Uri.IsWellFormedUriString(url, UriKind.Absolute))
				throw new ArgumentException(nameof(url));
			if (string.IsNullOrEmpty(title))
				throw new ArgumentNullException(nameof(title));
			if (string.IsNullOrEmpty(ffmpegPath))
				throw new ArgumentNullException(nameof(ffmpegPath));
			Url = url;
			Title = title;
			Duration = duration;
			_ytDlpProcFactory = ytDlpFactory ?? throw new ArgumentNullException(nameof(ytDlpFactory));
			_ffmpegPath = ffmpegPath;
			_cachedToString = $"{Title}; duration: {Duration}; url: {Url}";
		}

		public override string ToString() => _cachedToString;
	}
}
