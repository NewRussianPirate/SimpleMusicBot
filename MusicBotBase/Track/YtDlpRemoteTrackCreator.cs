using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BotInterface.SoundPlayer;
using MusicBotBase.Models.YtDlp;
using MusicBotBase.Utility;
using MusicBotBase.Utility.YtDlp;

namespace MusicBotBase.Track
{
	public sealed class YtDlpRemoteTrackCreator : IRemoteTrackCreator
	{
		private readonly IYtDlpProcessFactory _ytDlpProcFactory;

		private readonly IAsyncRemoteMediaInfoExtractor<MediaInfoJson, PlaylistItemInfoJson> _mediaInfoExtractor;

		private readonly string _ffmpegPath;

		public async Task<IRemoteTrack> CreateTrackFromUrlAsync(string url)
		{
			var trackInfo = await _mediaInfoExtractor.GetMediaInfoAsync(url);
			var track = new RemoteTrack(trackInfo.WebpageUrl, trackInfo.Title, trackInfo.Duration, _ytDlpProcFactory, _ffmpegPath);
			return track;
		}

		public async Task<IReadOnlyList<IRemoteTrack>> CreateTracksFromPlaylistAsync(string url)
		{
#if NET5_OR_GREATER
			System.Runtime.CompilerServices.Unsafe.SkipInit<PlaylistItemInfoJson>(out var playlistInfo);
#else
			PlaylistItemInfoJson playlistInfo;
#endif
			try
			{
				playlistInfo = await _mediaInfoExtractor.GetPlaylistInfoAsync(url);
			}
			catch (InvalidDataException)
			{
				var track = await CreateTrackFromUrlAsync(url);
				return new IRemoteTrack[] { track };
			}
			var plTitle = playlistInfo.PlaylistTitle;
			var tracks = new RemoteTrack[playlistInfo.PlaylistCount!.Value];
			if (playlistInfo.Entries == null)
				throw new InvalidDataException("Failed to extract playlist info from given url.");
			for (int i = 0; i < tracks.Length; i++)
				tracks[i] = new(playlistInfo.Entries[i].Url, playlistInfo.Entries[i].Title, TimeSpan.FromSeconds(playlistInfo.Entries[i].Duration), _ytDlpProcFactory, _ffmpegPath);
			return tracks;
		}

		public async Task<IRemoteTrack> CreateTrackFromPlaylistAsync(string url)
		{
#if NET5_OR_GREATER
			System.Runtime.CompilerServices.Unsafe.SkipInit<PlaylistItemInfoJson>(out var playlistInfo);
#else
			PlaylistItemInfoJson playlistInfo;
#endif
			try
			{
				playlistInfo = await _mediaInfoExtractor.GetPlaylistInfoAsync(url);
			}
			catch (InvalidDataException)
			{
				var track = await CreateTrackFromUrlAsync(url);
				return track;
			}
			playlistInfo = await _mediaInfoExtractor.GetPlaylistInfoAsync(url);
			var duration = TimeSpan.FromSeconds(playlistInfo.Entries.Sum(n => n.Duration));
			return new RemotePlaylistTrack((uint)playlistInfo.Entries!.Length, url, playlistInfo.PlaylistTitle, duration, _ytDlpProcFactory, _ffmpegPath);
		}

		public YtDlpRemoteTrackCreator(IYtDlpProcessFactory ytDlpProcFactory, IAsyncRemoteMediaInfoExtractor<MediaInfoJson, PlaylistItemInfoJson> mediaInfoExtractor,
			string ffmpegPath)
		{
			if (string.IsNullOrEmpty(ffmpegPath))
				throw new ArgumentNullException(nameof(ffmpegPath));
			_ytDlpProcFactory = ytDlpProcFactory ?? throw new ArgumentNullException(nameof(ytDlpProcFactory));
			_mediaInfoExtractor = mediaInfoExtractor ?? throw new ArgumentNullException(nameof(mediaInfoExtractor));
			_ffmpegPath = ffmpegPath;
		}
	}
}
