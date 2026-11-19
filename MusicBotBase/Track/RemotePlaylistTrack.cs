using System;
using System.IO;
using System.Threading.Tasks;
using MusicBotBase.Utility;
using MusicBotBase.Utility.YtDlp;

namespace MusicBotBase.Track
{
	public class RemotePlaylistTrack : RemoteTrack
	{
		public uint PlaylistEntriesCount { get; init; }

		public RemotePlaylistTrack(uint playlistEntries, string url, string title, TimeSpan duration, IYtDlpProcessFactory ytDlpFactory, string ffmpegPath) :
			base(url, title, duration, ytDlpFactory, ffmpegPath) => PlaylistEntriesCount = playlistEntries;

		public override string ToString() => $"Playlist title: {Title}, entries count: {PlaylistEntriesCount}, duration: {Duration}";

		public override ValueTask<Stream> OpenAsAnAudioStreamAsync() =>
			new ValueTask<Stream>(Task.Run<Stream>(() => new YtDlpFFmpegStream(_ytDlpProcFactory, _ffmpegPath, Url, false)));
	}
}
