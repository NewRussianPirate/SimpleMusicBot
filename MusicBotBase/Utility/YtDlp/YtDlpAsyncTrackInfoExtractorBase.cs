using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;

namespace MusicBotBase.Utility.YtDlp
{
	/// <summary>
	/// Base implementation for media info extraction with <see cref="IYtDlpProcessFactory"/>.
	/// </summary>
	/// <typeparam name="T"></typeparam>
	/// <typeparam name="TPlaylist"></typeparam>
	public abstract class YtDlpAsyncTrackInfoExtractorBase<T, TPlaylist> : IAsyncRemoteMediaInfoExtractor<T, TPlaylist>
	{
		protected readonly IYtDlpProcessFactory _processFactory;

		protected abstract ValueTask<T> GetMediaInfoInternal(Process ytDlp);

		protected abstract ValueTask<TPlaylist> GetPlaylistInfoInternal(Process ytDlp);

		protected virtual void OnYtDlpMediaInfoStderr(object? sender, DataReceivedEventArgs e)
		{
			throw new YtDlpException((Process)sender!, $"Failed to extract media info, yt-dlp stderr data received: {e.Data}");
		}

		protected virtual void OnYtDlpPlaylistInfoStderr(object? sender, DataReceivedEventArgs e)
		{
			throw new YtDlpException((Process)sender!, $"Failed to extract playlist info, yt-dlp stderr data received: {e.Data}");
		}

		/// <summary>
		/// Run yt-dlp process and get media info as <see cref="T"/>.
		/// </summary>
		/// <param name="url"></param>
		/// <returns></returns>
		/// <exception cref="YtDlpException">Failed to run yt-dlp process.</exception>
		public async ValueTask<T> GetMediaInfoAsync(string url)
		{
			var p = _processFactory.GetMediaInfoToStdio(url);
			p.EnableRaisingEvents = true;
			p.ErrorDataReceived += OnYtDlpMediaInfoStderr;

			try
			{
				if (!p.Start())
					throw new YtDlpException(p, "Failed to run yt-dlp process.");
				var res = await GetMediaInfoInternal(p);
#if NET5_0_OR_GREATER
                await p.WaitForExitAsync();
#else
				p.WaitForExit();
#endif
				return res;
			}
			finally
			{
				p.ErrorDataReceived -= OnYtDlpMediaInfoStderr;
				p.Dispose();
			}
		}

		/// <summary>
		/// Run yt-dlp process and get playlist info as <see cref="TPlaylist"/>
		/// </summary>
		/// <param name="url"></param>
		/// <returns></returns>
		/// <exception cref="YtDlpException">Failed to run yt-dlp process.</exception>
		/// <exception cref="InvalidDataException">Given url doesn't contains a playlist.</exception>
		public async ValueTask<TPlaylist> GetPlaylistInfoAsync(string url)
		{
			var p = _processFactory.GetPlaylistInfoToStdio(url);
			p.EnableRaisingEvents = true;
			p.ErrorDataReceived += OnYtDlpPlaylistInfoStderr;

			try
			{
				if (!p.Start())
					throw new YtDlpException(p, "Failed to run yt-dlp process.");
				var res = await GetPlaylistInfoInternal(p);
#if NET5_0_OR_GREATER
                await p.WaitForExitAsync();
#else
                p.WaitForExit();
#endif
                return res;
			}
			finally
			{
				p.ErrorDataReceived -= OnYtDlpPlaylistInfoStderr;
				p.Dispose();
			}
		}

		public YtDlpAsyncTrackInfoExtractorBase(IYtDlpProcessFactory processFactory) => _processFactory = processFactory;
	}
}
