using System;
using System.Diagnostics;

namespace MusicBotBase.Utility.FFMPEG
{
	/// <summary>
	/// Represents error that occur during ffmpeg process execution.
	/// </summary>
	public class FFmpegException : Exception
	{
		/// <summary>
		/// FFmpeg process with error. Can be null.
		/// </summary>
		public Process? FFmpeg { get; protected set; }

		public FFmpegException(string msg) : base(msg) { }

		public FFmpegException(Process? fFmpeg, string msg) : this(msg)
		{
			FFmpeg = fFmpeg;
		}
	}
}
