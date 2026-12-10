using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using LibTrack = ATL.Track;

namespace MusicBotBase.Track
{
	public class AudioFilesGrouper : AudioFileGrouperBase
	{
		protected IOrderedEnumerable<LibTrack> OrderTracksByNumber() =>
				SelectAudioFilesFromMusicDirectories()
				.OrderBy(n =>
				{
					if (n.TrackNumber == null)
						return 0;
					return n.TrackNumber.Value;
				});

		protected IEnumerable<LibTrack>? SelectAudioFilesFromMusicDirectories()
		{
			if (_filesHandler.MusicDirectories == null || _filesHandler.MusicDirectories.Length == 0)
				return null;
			return _filesHandler.AllDirectories.SelectMany(n => n.EnumerateFiles("*", SearchOption.TopDirectoryOnly))
				.Where(n => _filesHandler.AudioFilesExtensions.Contains(n.Extension))
				.Select(n => new LibTrack(n.FullName));
		}

		public override IReadOnlyDictionary<string, IReadOnlyList<string>>? GroupByAlbumArtists()
		{
			if (_filesHandler.MusicDirectories == null || _filesHandler.MusicDirectories.Length == 0)
				return null;

			return OrderTracksByNumber().GroupBy(n => string.IsNullOrWhiteSpace(n.AlbumArtist) ? "No artist" : n.AlbumArtist)
			.ToDictionary(k => k.Key, n => (IReadOnlyList<string>)n.Select(t => t.Path).ToList());
		}

		public override IReadOnlyList<KeyValuePair<string, IReadOnlyList<string>>>? GroupByAlbums()
		{
			if (_filesHandler.MusicDirectories == null || _filesHandler.MusicDirectories.Length == 0)
				return null;

			var byArtists = GroupAlbumsByArtist();

			// Keep different albums by different artists separate.
			return byArtists.SelectMany(n => n.Value).ToList();
		}

		public override IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyList<string>>>? GroupAlbumsByArtist()
		{
			if (_filesHandler.MusicDirectories == null || _filesHandler.MusicDirectories.Length == 0)
				return null;

			var res = new Dictionary<string, IReadOnlyDictionary<string, IReadOnlyList<string>>>();

			return OrderTracksByNumber()
				.GroupBy(n => string.IsNullOrWhiteSpace(n.AlbumArtist) ? "No artist" : n.AlbumArtist)
				.ToDictionary(k => k.Key, v => (IReadOnlyDictionary<string, IReadOnlyList<string>>)v.GroupBy(n => string.IsNullOrWhiteSpace(n.Album) ? "No album" : n.Album)
				.ToDictionary(k => k.Key, v => (IReadOnlyList<string>)v.Select(n => n.Path).ToList()));
		}

		public AudioFilesGrouper(ILocalAudioFilesHandler audioFilesHandler) : base(audioFilesHandler) { }
	}
}
