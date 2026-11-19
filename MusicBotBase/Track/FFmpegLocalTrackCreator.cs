using System;
using BotInterface.SoundPlayer;

namespace MusicBotBase.Track
{
	/// <summary>
	/// Create <see cref="LocalTrack"/> for FFmpeg media stream dispatching.
	/// </summary>
	public sealed class FFmpegLocalTrackCreator : ILocalTrackCreator
	{
		private string _ffmpegPath;

		private string? _formatStr;

		public ITrack CreateTrack(string filePath) => new LocalTrack(filePath, _ffmpegPath, _formatStr);

		public FFmpegLocalTrackCreator(string ffmpegPath, string? formatStr)
		{
			_ffmpegPath = string.IsNullOrEmpty(ffmpegPath) ? throw new ArgumentNullException(nameof(ffmpegPath)) : ffmpegPath;
			_formatStr = formatStr;
		}
	}
}
