using BotInterface.SoundPlayer;

namespace MusicBotBase.SoundPlayer
{
    public interface IAsyncSoundPlayerBuilder
    {
        IAsyncSoundPlayer BuildSoundPlayer();

        IAsyncSoundPlayer BuildSoundPlayer(IPlaylistQueue playlist);
    }
}
