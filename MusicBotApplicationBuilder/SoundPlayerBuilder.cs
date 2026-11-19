using System;
using BotInterface.SoundPlayer;
using MusicBotBase.SoundPlayer;
using SoundPlayer;

namespace MusicBotApplicationBuilder
{
    public class SoundPlayerBuilder : IAsyncSoundPlayerBuilder
    {
        private IPlaylistQueue _queue;

		public IAsyncSoundPlayer BuildSoundPlayer() => new AsyncSoundPlayer(_queue);

		public SoundPlayerBuilder(IPlaylistQueue queue) => _queue = queue ?? throw new ArgumentNullException(nameof(queue));

        public SoundPlayerBuilder() => _queue = new PlaylistQueue();
    }
}
