using System.Threading.Tasks;

namespace MusicBotBase.Utility
{
	/// <summary>
	/// Asynchronously get info of remote media.
	/// </summary>
	/// <typeparam name="T">Media info for single file.</typeparam>
	/// <typeparam name="TPlaylist">Playlist media info.</typeparam>
	public interface IAsyncRemoteMediaInfoExtractor<T, TPlaylist>
	{
		ValueTask<T> GetMediaInfoAsync(string url);

		ValueTask<TPlaylist> GetPlaylistInfoAsync(string url);
	}
}
