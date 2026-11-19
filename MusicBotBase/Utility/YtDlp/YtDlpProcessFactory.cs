using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

namespace MusicBotBase.Utility.YtDlp
{
	public sealed class YtDlpProcessFactory : IYtDlpProcessFactory
	{
		public sealed class YtDlpProcessFactoryBuilder
		{
			StringBuilder sb = new();

			readonly string _ytDlpPath;

			bool _extractAudio;

			string? _ytLogin;

			string? _ytPass;

			string? _downloader;

			string? _downloaderArgs;

			string? _cookiesFromBrowser;

			string? _twoFactor;

			public YtDlpProcessFactory BuildDefault(bool extractAudio = false) => new YtDlpProcessFactory(_ytDlpPath, extractAudio);

			public YtDlpProcessFactoryBuilder ResetAll()
			{
				_extractAudio = default;
				_ytLogin = default;
				_ytPass = default;
				_downloader = default;
				_downloaderArgs = default;
				_cookiesFromBrowser = default;
				return this;
			}

			public YtDlpProcessFactoryBuilder ExtractAudio()
			{
				_extractAudio = true;
				return this;
			}

			public YtDlpProcessFactoryBuilder WithYtLogin(string? login)
			{
				if (string.IsNullOrEmpty(login))
					return this;
				_ytLogin = login;
				return this;
			}

			public YtDlpProcessFactoryBuilder WithYtPassword(string? password)
			{
				if (string.IsNullOrEmpty(password))
					return this;
				_ytPass = password;
				return this;
			}

			public YtDlpProcessFactoryBuilder WithCookiesFromBrowser(string? browserArg)
			{
				if (string.IsNullOrEmpty(browserArg))
					return this;
				_cookiesFromBrowser = browserArg;
				return this;
			}

			public YtDlpProcessFactoryBuilder WithDownloader(string? downloaderName)
			{
				if (string.IsNullOrEmpty(downloaderName))
					return this;
				_downloader = downloaderName;
				return this;
			}

			public YtDlpProcessFactoryBuilder WithDownloaderArgs(string? downloaderArgs)
			{
				if (string.IsNullOrEmpty(downloaderArgs))
					return this;
				_downloaderArgs = $"\"{downloaderArgs}\"";
				return this;
			}

			public YtDlpProcessFactoryBuilder With2Factor(string? twoFactor)
			{
				if (string.IsNullOrEmpty(twoFactor))
					return this;
				_twoFactor = twoFactor;
				return this;
			}

			public YtDlpProcessFactory Build()
			{
				StringBuilder sb = new();
				if (!string.IsNullOrEmpty(_ytLogin))
				{
					sb.Append("-u ");
					sb.Append(_ytLogin);
				}

				if (!string.IsNullOrEmpty(_ytPass))
				{
					sb.Append(" -p ");
					sb.Append(_ytPass);
				}

				if (!string.IsNullOrEmpty(_cookiesFromBrowser))
				{
					sb.Append(" --cookies-from-browser ");
					sb.Append(_cookiesFromBrowser);
				}

				if (!string.IsNullOrEmpty(_twoFactor))
				{
					sb.Append(" -2 ");
					sb.Append(_twoFactor);
				}

				var sharedArgs = sb.ToString();

				if (_extractAudio)
					sb.Append(" -x ");

				if (!string.IsNullOrEmpty(_downloader))
				{
					sb.Append(" --downloader ");
					sb.Append(_downloader);
				}

				if (!string.IsNullOrEmpty(_downloaderArgs))
				{
					sb.Append(" --downloader-args ");
					sb.Append(_downloaderArgs);
				}

				sb.Append(' ');
				var streamArgs = sb.ToString();

				return new YtDlpProcessFactory(
					_ytDlpPath,
					streamArgs + YtDlpProcessFactory.GET_STREAM_NO_PLAYLIST,
					streamArgs + YtDlpProcessFactory.GET_STREAM_PLAYLIST,
					sharedArgs + YtDlpProcessFactory.METADATA_SINGLE_ARGS,
					sharedArgs + YtDlpProcessFactory.METADATA_PLAYLIST_ARGS);
			}

			public YtDlpProcessFactoryBuilder(string ytDlpPath)
			{
				if (string.IsNullOrEmpty(ytDlpPath))
					throw new ArgumentNullException(nameof(ytDlpPath));
				_ytDlpPath = ytDlpPath;
			}
		}

		private const string GET_STREAM_PLAYLIST = "--no-warnings --no-progress -q -o - ";
		private const string GET_STREAM_NO_PLAYLIST = "--no-warning --no-progress --no-playlist -q -o - ";

		private const string METADATA_SINGLE_ARGS_0 = "--no-warnings --no-playlist --no-progress -s --no-download ";
		private const string METADATA_SINGLE_ARGS_1 = @"--print ""%(.{original_url,webpage_url,title,filename,channel,duration_string})j"" ";

		// Get media metadata as json to stdout.
		private const string METADATA_SINGLE_ARGS = METADATA_SINGLE_ARGS_0 + METADATA_SINGLE_ARGS_1;

		private const string METADATA_PLAYLIST_ARGS = "--no-warnings --flat-playlist --no-progress -s --no-download --dump-single-json ";

		private readonly string _getSingleTrackStream;

		private readonly string _getPlaylistStream;

		private readonly string _getMetadataSingle;

		private readonly string _getMetadataPlaylist;

		public string YtDlpPath { get; init; }

		private Process CreateYtDlpProcess()
		{
			var ytDlp = new Process();
			ytDlp.StartInfo = new ProcessStartInfo
			{
				FileName = YtDlpPath,
				RedirectStandardError = true,
				RedirectStandardOutput = true,
				CreateNoWindow = true,
				UseShellExecute = false
			};
			return ytDlp;
		}

		public Process GetMediaInfoToStdio(string url)
		{
			var proc = CreateYtDlpProcess();
			proc.StartInfo.Arguments = _getMetadataSingle + url;
			return proc;
		}

		public Process GetMediaStreamToStdio(string url)
		{

			var proc = CreateYtDlpProcess();
			proc.StartInfo.Arguments = _getSingleTrackStream + url;
			return proc;
		}

		public Process GetPlaylistInfoToStdio(string url)
		{

			var proc = CreateYtDlpProcess();
			proc.StartInfo.Arguments = _getMetadataPlaylist + url;
			return proc;
		}

		public Process GetPlaylistStreamToStdio(string url)
		{

			var proc = CreateYtDlpProcess();
			proc.StartInfo.Arguments = _getPlaylistStream + url;
			return proc;
		}

#pragma warning disable CS8618
		private YtDlpProcessFactory(string ytDlpPath)
		{
			if (string.IsNullOrEmpty(ytDlpPath))
				throw new ArgumentNullException(nameof(ytDlpPath));
			YtDlpPath = ytDlpPath;
		}
#pragma warning restore CS8618

		// For builder class.
		private YtDlpProcessFactory(string ytDlpPath, string noPlaylistStream, string playlistStream, string metadataArgs, string metadataPlaylistArgs) :
			this(ytDlpPath)
		{
			ThrowOnEmptyString(noPlaylistStream, nameof(noPlaylistStream));
			ThrowOnEmptyString(playlistStream, nameof(playlistStream));
			ThrowOnEmptyString(metadataArgs, nameof(metadataArgs));
			ThrowOnEmptyString(metadataPlaylistArgs, nameof(metadataPlaylistArgs));
			_getSingleTrackStream = noPlaylistStream;
			_getPlaylistStream = playlistStream;
			_getMetadataSingle = metadataArgs;
			_getMetadataPlaylist = metadataPlaylistArgs;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void ThrowOnEmptyString(string str, string varName)
		{
			if (string.IsNullOrEmpty(str))
				throw new ArgumentNullException(varName);
		}

		public YtDlpProcessFactory(string ytDlpPath, bool extractAudio) : this(ytDlpPath)
		{
			_getSingleTrackStream = extractAudio ? "-x " + GET_STREAM_NO_PLAYLIST : GET_STREAM_NO_PLAYLIST;
			_getPlaylistStream = extractAudio ? "-x " + GET_STREAM_PLAYLIST : GET_STREAM_PLAYLIST;
			_getMetadataSingle = METADATA_SINGLE_ARGS;
			_getMetadataPlaylist = METADATA_PLAYLIST_ARGS;
		}

		public YtDlpProcessFactory(string ytDlpPath, bool extractAudio, string customStreamSingleArgs,
			string customStreamPlaylistArgs) : this(ytDlpPath, extractAudio)
		{
			ThrowOnEmptyString(customStreamSingleArgs, nameof(customStreamSingleArgs));
			ThrowOnEmptyString(customStreamPlaylistArgs, nameof(customStreamPlaylistArgs));

			_getSingleTrackStream = extractAudio ? "-x " + customStreamSingleArgs : customStreamSingleArgs;
			_getPlaylistStream = extractAudio ? "-x " + customStreamPlaylistArgs : customStreamPlaylistArgs;
			_getMetadataSingle = METADATA_SINGLE_ARGS;
			_getMetadataPlaylist = METADATA_PLAYLIST_ARGS;
		}

		public YtDlpProcessFactory(string ytDlpPath, bool extractAudio, string customStreamSingleArgs,
			string customStreamPlaylistArgs, string metadataArgs, string metadataPlaylistArgs) : this(ytDlpPath, extractAudio)
		{
			ThrowOnEmptyString(customStreamSingleArgs, nameof(customStreamSingleArgs));
			ThrowOnEmptyString(customStreamPlaylistArgs, nameof(customStreamPlaylistArgs));
			ThrowOnEmptyString(metadataArgs, nameof(metadataArgs));
			ThrowOnEmptyString(metadataPlaylistArgs, nameof(metadataPlaylistArgs));
			ThrowOnEmptyString(customStreamPlaylistArgs, nameof(customStreamPlaylistArgs));

			_getSingleTrackStream = customStreamPlaylistArgs;
			_getPlaylistStream = customStreamPlaylistArgs;
			_getMetadataSingle = metadataArgs;
			_getMetadataPlaylist = metadataPlaylistArgs;
		}

		public YtDlpProcessFactory(string ytDlpPath, bool extractAudio, string ytLogin, string YtPass, string cookiesFromBrowser,
			int? twoFactor) : this(ytDlpPath)
		{
			var sb = new StringBuilder();
			if (extractAudio)
				sb.Append("-x ");
			sb.Append(" -u ");
			sb.Append(ytLogin);
			sb.Append(" -p ");
			sb.Append(YtPass);
			if (twoFactor != null)
			{
				sb.Append(" -2 ");
				sb.Append(twoFactor.Value);
			}
			sb.Append(" --cookies-from-browser ");
			sb.Append(cookiesFromBrowser);
			var args = sb.ToString();
			_getSingleTrackStream = args + GET_STREAM_NO_PLAYLIST;
			_getPlaylistStream = args + GET_STREAM_PLAYLIST;
			_getMetadataSingle = args + METADATA_SINGLE_ARGS;
			_getMetadataPlaylist = args + METADATA_PLAYLIST_ARGS;
		}
	}
}
