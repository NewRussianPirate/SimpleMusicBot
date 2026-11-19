using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace MusicBotBase.Track
{
	public sealed class LocalTrackHandler : ILocalTrackHandler
	{
		private struct LazyBox<T> where T : class
		{
			private T? _obj;

			private Func<T?> _ctor;

			public T? Value
			{
				get
				{
					if (_obj == null)
						_obj = _ctor();
					return _obj;
				}
			}

			public void Reset() => _obj = null;

			public LazyBox(Func<T?> ctor) => _ctor = ctor ?? throw new ArgumentNullException(nameof(ctor));
		}

		private readonly ILogger _logger;

		private DirectoryInfo[]? _allDirs;

		private LazyBox<Dictionary<string, List<FileInfo>>> _albums;

#if NET9_0_OR_GREATER
		private readonly System.Threading.Lock _sync = new();
#else
		private readonly object _sync = new();
#endif

		public DirectoryInfo[]? MusicDirectories { get; init; }

		public DirectoryInfo[]? AllDirectories
		{
			get
			{
				lock (_sync)
				{
					return _allDirs;
				}
			}
		}

		public string[] MusicFilesExtensions { get; init; }

		public event EventHandler? MusicCacheUpdated;

		private Dictionary<string, List<FileInfo>> UpdateCachedAlbums()
		{
			lock (_sync)
			{
				var res = new Dictionary<string, List<FileInfo>>();
				var albums = _allDirs.SelectMany(n => n.EnumerateFiles("*", SearchOption.TopDirectoryOnly)).Where(n => MusicFilesExtensions.Contains(n.Extension))
					.OrderBy(n =>
					{
						var t = new ATL.Track(n.FullName);
						if (t.TrackNumber == null)
							return 0;
						return t.TrackNumber.Value;
					})
					.GroupBy(n => new ATL.Track(n.FullName).Album);

				string key;

				foreach (var group in albums)
				{
					if (string.IsNullOrEmpty(group.Key))
						key = "No album";
					else
						key = group.Key;
					var fileList = new List<FileInfo>();
					foreach (var file in group)
						fileList.Add(file);
					res.Add(key, fileList);
				}
				return res;
			}
		}

		/// <summary>
		/// Get an iterator for all albums in all specified music directories. Tracks in album sorted by a track number.
		/// </summary>
		public IReadOnlyDictionary<string, IReadOnlyList<FileInfo>>? GetAllAlbums()
		{
			lock (_sync)
			{
				return (IReadOnlyDictionary<string, IReadOnlyList<FileInfo>>?)_albums.Value;
			}
		}

		public void UpdateMusicCache()
		{
			lock (_sync)
			{
				_allDirs = GetAllDirectories();
				_albums.Reset();
			}
			MusicCacheUpdated?.Invoke(this, null);
		}

		private DirectoryInfo[]? GetAllDirectories()
		{
			if (MusicDirectories == null)
				return null;
			return MusicDirectories.SelectMany(n => n.EnumerateDirectories("*", SearchOption.AllDirectories)).
				Where(n =>
				{
					foreach (var file in n.EnumerateFiles("*", SearchOption.AllDirectories))
					{
						if (MusicFilesExtensions.Contains(file.Extension))
							return true;
					}
					return false;
				}).Concat(MusicDirectories)
				.OrderBy(n => n.Name).ToArray();
		}

		public LocalTrackHandler(ILogger logger, DirectoryInfo[]? musicDirs, string[]? musicFilesExtensions = null)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
			MusicDirectories = musicDirs;
			if (musicFilesExtensions == null || musicFilesExtensions.Length == 0)
				MusicFilesExtensions = new[]
				{
					".mp3",
					".mp4",
					".opus",
					".webm"
				};
			else
				MusicFilesExtensions = musicFilesExtensions;
			_allDirs = GetAllDirectories();
			_albums = new(UpdateCachedAlbums);
		}
	}
}
