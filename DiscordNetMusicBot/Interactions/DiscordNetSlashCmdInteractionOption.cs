using System.Runtime.CompilerServices;
using BotInterface.Interactions;
using BotInterface.SlashCommands;
using Discord.WebSocket;

namespace DiscordNetMusicBot.Interactions
{
    public readonly struct DiscordNetSlashCmdInteractionOption : ISlashCommandAppInteractionOption<DiscordNetSlashCmdInteractionOption>
    {
        private readonly SocketSlashCommandDataOption _cmdDataOption;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ApplicationCommandOptionType ConvertType(Discord.ApplicationCommandOptionType type) => type switch
        {
            Discord.ApplicationCommandOptionType.SubCommand => ApplicationCommandOptionType.SubCommand,
            Discord.ApplicationCommandOptionType.SubCommandGroup => ApplicationCommandOptionType.SubCommandGroup,
            Discord.ApplicationCommandOptionType.User => ApplicationCommandOptionType.User,
            Discord.ApplicationCommandOptionType.String => ApplicationCommandOptionType.String,
            Discord.ApplicationCommandOptionType.Role => ApplicationCommandOptionType.Role,
            Discord.ApplicationCommandOptionType.Number => ApplicationCommandOptionType.Number,
            Discord.ApplicationCommandOptionType.Mentionable => ApplicationCommandOptionType.Mentionable,
            Discord.ApplicationCommandOptionType.Integer => ApplicationCommandOptionType.Integer,
            Discord.ApplicationCommandOptionType.Channel => ApplicationCommandOptionType.Channel,
            Discord.ApplicationCommandOptionType.Boolean => ApplicationCommandOptionType.Boolean,
            Discord.ApplicationCommandOptionType.Attachment => ApplicationCommandOptionType.Attachment,
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        public readonly IEnumerable<DiscordNetSlashCmdInteractionOption>? Options
        {
            get
            {
                var options = _cmdDataOption.Options;
                if (options == null)
                    return null;
                return _cmdDataOption.Options.Select(n => new DiscordNetSlashCmdInteractionOption(n));
            }
        }

        public readonly ApplicationCommandOptionType Type => ConvertType(_cmdDataOption.Type);

        public readonly string Name => _cmdDataOption.Name;

        public object Value => _cmdDataOption.Value;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DiscordNetSlashCmdInteractionOption(SocketSlashCommandDataOption cmdDataOption) =>
            _cmdDataOption = cmdDataOption ?? throw new ArgumentNullException(nameof(cmdDataOption));
    }
}
