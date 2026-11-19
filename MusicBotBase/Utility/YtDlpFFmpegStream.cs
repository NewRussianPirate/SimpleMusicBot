using MusicBotBase.Utility.FFMPEG;
using MusicBotBase.Utility.YtDlp;
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace MusicBotBase.Utility
{
	internal sealed class YtDlpFFmpegStream : Stream
	{
		private readonly Process _ytDlp;
		private readonly Process _ffmpeg;

		public readonly string Url;

		public string FFmpegPath => _ffmpeg.StartInfo.FileName;
		public string YtDlpPath => _ytDlp.StartInfo.FileName;

		public override bool CanRead => _ffmpeg.StandardOutput.BaseStream.CanRead;

		public override bool CanSeek => _ffmpeg.StandardOutput.BaseStream.CanSeek;

		public override bool CanWrite => false;

		public override long Length => _ffmpeg.StandardOutput.BaseStream.Length;

		public override long Position
		{
			get => _ffmpeg.StandardOutput.BaseStream.Position;
			set => _ffmpeg.StandardOutput.BaseStream.Position = value;
		}

		private void OnYtDlpStderr(object? sender, DataReceivedEventArgs e) => throw new YtDlpException(_ytDlp, $"yt-dlp error occurs: {e.Data}");

		private void OnFFmpegStderr(object? sender, DataReceivedEventArgs e) => throw new FFmpegException(_ffmpeg, $"ffmpeg error occurs: {e.Data}");

		private void OnYtDlpExit(object? sender, EventArgs e)
		{
			_ytDlp.Exited -= OnYtDlpExit;
			_ytDlp.ErrorDataReceived -= OnYtDlpStderr;
			if (_ytDlp.ExitCode != 0)
				throw new YtDlpException(_ytDlp, $"yt-dlp has exited with code {_ytDlp.ExitCode}.");
		}

		private void OnFFmpegExit(object? sender, EventArgs e)
		{
			_ffmpeg.Exited -= OnFFmpegExit;
			_ffmpeg.ErrorDataReceived -= OnFFmpegExit;
			if (_ffmpeg.ExitCode != 0)
				throw new FFmpegException(_ffmpeg, $"FFmpeg has exited with code {_ffmpeg.ExitCode}.");
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private Process CreateFFmpegProc(string ffmpegPath)
		{
			var ffmpeg = new Process();
			ffmpeg.StartInfo = new ProcessStartInfo()
			{
				FileName = ffmpegPath,
				// Redirecting stderr can cause deadlock if stderr stream not handled properly.
				RedirectStandardError = false,
				RedirectStandardOutput = true,
				RedirectStandardInput = true,
				UseShellExecute = false,
				CreateNoWindow = true,
				Arguments = $@"-err_detect ignore_err -i pipe:0 -ac 2 -f s16le -ar 48000 pipe:1"
			};
			ffmpeg.Exited += OnFFmpegExit;
			ffmpeg.ErrorDataReceived += OnFFmpegStderr;
			return ffmpeg;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private Process CreateYtDlpProc(string ytDlpPath, string? preArgs, string url)
		{
			var ytDlp = new Process();
			ytDlp.StartInfo = new ProcessStartInfo()
			{
				FileName = ytDlpPath,
				RedirectStandardError = true,
				RedirectStandardOutput = true,
				RedirectStandardInput = true,
				UseShellExecute = false,
				CreateNoWindow = true,
				Arguments = preArgs == null ? "-o - " + url : preArgs + " " + url
			};
			ytDlp.Exited += OnYtDlpExit;
			ytDlp.ErrorDataReceived += OnYtDlpStderr;
			return ytDlp;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void RunAndWaitForInputIdle()
		{
			if (!_ytDlp.Start())
				throw new InvalidOperationException("Failed to run yt-dlp process.");
			//_ytDlp.WaitForInputIdle();
			if (!_ffmpeg.Start())
				throw new InvalidOperationException("Failed to run ffmpeg process.");
			//_ffmpeg.WaitForInputIdle();
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing)
			{
				_ytDlp.ErrorDataReceived -= OnYtDlpStderr;
				_ffmpeg.ErrorDataReceived -= OnFFmpegStderr;
				_ytDlp.Exited -= OnYtDlpExit;
				_ffmpeg.Exited -= OnFFmpegExit;
				_ytDlp.StandardOutput.BaseStream.Dispose();
				_ytDlp.Dispose();
				_ffmpeg.StandardInput.BaseStream.Dispose();
				_ffmpeg.StandardOutput.BaseStream.Dispose();
				_ffmpeg.Dispose();
			}
		}

		public override void Flush() => _ffmpeg.StandardOutput.BaseStream.Flush();

		public override int Read(byte[] buffer, int offset, int count) => _ffmpeg.StandardOutput.BaseStream.Read(buffer, offset, count);

		public override long Seek(long offset, SeekOrigin origin) => _ffmpeg.StandardOutput.BaseStream.Seek(offset, origin);

		public override void SetLength(long value) => _ffmpeg.StandardOutput.BaseStream.SetLength(value);

		public override void Write(byte[] buffer, int offset, int count) => _ffmpeg.StandardOutput.BaseStream.Write(buffer, offset, count);

		public async override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
		{
			// This should never happen
			if (_ytDlp.HasExited || _ffmpeg.HasExited)
				throw new InvalidOperationException(_ytDlp.HasExited ? "yt-dlp proc exited." : "ffmpeg proc exited.");

			Stream ytDlpStdout = _ytDlp.StandardOutput.BaseStream;
			Stream ffmpegStdin = _ffmpeg.StandardInput.BaseStream;
			Stream ffmpegStdout = _ffmpeg.StandardOutput.BaseStream;
			var ytDlpWritter = Task.Run(async () =>
			{
				await ytDlpStdout.CopyToAsync(ffmpegStdin, bufferSize, cancellationToken);
				//await ffmpegStdin.FlushAsync();
				ffmpegStdin.Close(); // Should i use dispose here?..
			}, cancellationToken);

			var ffmpegWritter = Task.Run(async () =>
			{
				await ffmpegStdout.CopyToAsync(destination, bufferSize, cancellationToken);
				await ffmpegStdout.FlushAsync();
			}, cancellationToken);

			await Task.WhenAll(ytDlpWritter, ffmpegWritter);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="ytDlp"></param>
		/// <param name="ffmpegPath"></param>
		/// <param name="url">Url of a remote resource. Must be validated on the caller side.</param>
		/// <exception cref="ArgumentNullException"></exception>
		/// <exception cref="ArgumentException"></exception>
		public YtDlpFFmpegStream(Process ytDlp, string ffmpegPath, string url)
		{
			if (ytDlp == null)
				throw new ArgumentNullException(nameof(ytDlp));
			if (string.IsNullOrEmpty(ffmpegPath))
				throw new ArgumentException($"{nameof(ffmpegPath)}");
			_ytDlp = ytDlp;
			_ffmpeg = CreateFFmpegProc(ffmpegPath);
			Url = url;
			_ytDlp.ErrorDataReceived += OnYtDlpStderr;
			_ytDlp.Exited += OnYtDlpExit;
			RunAndWaitForInputIdle();
		}

		public YtDlpFFmpegStream(IYtDlpProcessFactory factory, string ffmpegPath, string url, bool noPlaylist = true)
			: this(noPlaylist ? factory.GetMediaStreamToStdio(url) : factory.GetPlaylistStreamToStdio(url), ffmpegPath, url) { }

		public YtDlpFFmpegStream(string ytDlpPath, string? ytDlpPreArgs, string ffmpegPath, string url)
		{
			if (string.IsNullOrEmpty(ytDlpPath))
				throw new ArgumentException($"{nameof(ytDlpPath)}");
			_ytDlp = CreateYtDlpProc(ytDlpPath, ytDlpPreArgs, url);
			_ffmpeg = CreateFFmpegProc(ffmpegPath);
			Url = url;
			RunAndWaitForInputIdle();
		}
	}
}
