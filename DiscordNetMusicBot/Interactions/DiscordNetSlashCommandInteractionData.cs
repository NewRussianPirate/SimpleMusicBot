using System.Runtime.CompilerServices;
using BotInterface.Interactions;
using Discord.WebSocket;

namespace DiscordNetMusicBot.Interactions
{
    public struct DiscordNetSlashCommandInteractionData : IDiscordAppInteractionData<DiscordNetSlashCmdInteractionOption>
    {
        private readonly SocketSlashCommandData _data;

        private List<DiscordNetSlashCmdInteractionOption>? _options = null;

        public string Name => _data.Name;

        public ulong CommandId => _data.Id;

        public IReadOnlyCollection<DiscordNetSlashCmdInteractionOption>? Options
        {
            get
            {
                if (_data.Options == null)
                    return null;
                if (_options != null)
                    return _options;

                _options = new(_data.Options.Count);
                foreach (var op in _data.Options)
                    _options.Add(new(op));

                return _options;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DiscordNetSlashCommandInteractionData(SocketSlashCommandData data) =>
            _data = data ?? throw new ArgumentNullException(nameof(data));
    }
}
