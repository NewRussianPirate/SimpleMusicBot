using System.Collections.Generic;
using System.Threading.Tasks;
using BotInterface.SoundPlayer;

namespace MusicBotBase.Track
{
	public interface IRemoteTrackCreator
	{
		/// <summary>
		/// Create <see cref="IRemoteTrack"/> instance from a resource on the given url.
		/// </summary>
		Task<IRemoteTrack> CreateTrackFromUrlAsync(string url);

		/// <summary>
		/// Get all playlist's items as <see cref="IAsyncEnumerable{T}"/>.
		/// </summary>
		Task<IReadOnlyList<IRemoteTrack>> CreateTracksFromPlaylistAsync(string url);

		/// <summary>
		/// Get playlist as a single <see cref="IRemoteTrack"/>.
		/// </summary>
		Task<IRemoteTrack> CreateTrackFromPlaylistAsync(string url);
	}
}
