using System;
using System.Diagnostics;

namespace MusicBotBase.Utility.YtDlp
{
	/// <summary>
	/// Represents error during yt-dlp execution.
	/// </summary>
	public class YtDlpException : Exception
	{
		public Process? YtDlp { get; protected set; }

		public YtDlpException(string message) : base(message) { }

		public YtDlpException(Process? ytDlp, string msg) : base(msg)
		{
			YtDlp = ytDlp;
		}
	}
}
