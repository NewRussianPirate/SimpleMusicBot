using BotInterface.SoundPlayer;

namespace MusicBotBase.Track
{
    public interface ILocalTrackCreator
    {
        ITrack CreateTrack(string filePath);
    }
}
