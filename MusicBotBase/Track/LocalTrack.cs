using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using BotInterface.SoundPlayer;
using MusicBotBase.Utility.FFMPEG;

namespace MusicBotBase.Track
{
	/// <summary>
	/// Represent local file as <see cref="ITrack"/>. Reqires FFmpeg.
	/// </summary>
	public class LocalTrack : ITrack
	{
		protected readonly string _path;

		protected readonly string _ffmpegPath;

		protected readonly string _title;

		protected readonly TimeSpan _duration;

		protected readonly string? _strFormat;

		protected static Stream CreateFFmpeg(string filePath, string ffmpegPath)
		{
			var p = Process.Start(new ProcessStartInfo()
			{
				Arguments = $"-hide_banner -nostats -loglevel panic -i \"{filePath}\" -ac 2 -f s16le -ar 48000 -b:a 128k pipe:1",
				FileName = ffmpegPath,
				RedirectStandardError = true,
				RedirectStandardOutput = true,
				UseShellExecute = false,
				CreateNoWindow = true,
			});
			if (p == null)
				throw new FFmpegException("Failed to start ffmpeg process.");
			return p.StandardOutput.BaseStream;
		}

		/// <summary>
		/// Open track as audio <see cref="Stream"/>. By default uses interop with FFmpeg.
		/// </summary>
		/// <returns>Media file converted to valid audio format for discord by ffmpeg as <see cref="Stream"/></returns>
		/// <exception cref="FileNotFoundException">Cannot create stream because associated file not found.</exception>
		public virtual ValueTask<Stream> OpenAsAnAudioStreamAsync()
		{
			if (!File.Exists(_path))
				throw new FileNotFoundException($"File represented this track doesn't exists.", _path);
			return new ValueTask<Stream>(Task.Run(() => CreateFFmpeg(_path, _ffmpegPath)));
		}

		public string Title => _title;

		public TimeSpan Duration => _duration;

		public LocalTrack(string path, string ffmpegPath, string? formatStr = null)
		{
			if (string.IsNullOrEmpty(path))
				throw new ArgumentNullException($"{nameof(path)}");
			if (string.IsNullOrEmpty(ffmpegPath))
				throw new ArgumentNullException($"{nameof(ffmpegPath)}");
			_ffmpegPath = ffmpegPath;
			_path = path;
			var trackInfo = new ATL.Track(path);
			if (string.IsNullOrEmpty(trackInfo.Title))
				_title = path.Substring(0, path.LastIndexOf(Path.DirectorySeparatorChar));
			else
				_title = trackInfo.Title;
			_duration = TimeSpan.FromSeconds(trackInfo.Duration);
			_strFormat = formatStr;
		}

		public override string ToString()
		{
			if (string.IsNullOrEmpty(_strFormat))
				return $"Title: {Title}; duration: {Duration}";
			else return string.Format(_strFormat!, _title, _duration);
		}
	}
}
