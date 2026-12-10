using BotInterface.SoundPlayer;
using MusicBotBase.SoundPlayer;
using SoundPlayer;

namespace MusicBotApplicationBuilder
{
	public class SoundPlayerBuilder : IAsyncSoundPlayerBuilder
	{
		public IAsyncSoundPlayer BuildSoundPlayer(IPlaylistQueue queue) => new AsyncSoundPlayer(queue);

		public IAsyncSoundPlayer BuildSoundPlayer() => new AsyncSoundPlayer();
	}
}
