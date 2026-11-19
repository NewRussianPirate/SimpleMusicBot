using BIC = BotInterface.Channels;
using BIS = BotInterface.SlashCommands;
using Discord;
using System.Runtime.CompilerServices;

namespace DiscordNetMusicBot.Utility
{
    internal static class BotAbstractionsEnumConverter
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static BIC.ChannelType ToChannelType(ChannelType ct) => ct switch
        {
            ChannelType.Text => BIC.ChannelType.Text,
            ChannelType.DM => BIC.ChannelType.DM,
            ChannelType.Voice => BIC.ChannelType.Voice,
            ChannelType.Group => BIC.ChannelType.Group,
            ChannelType.Media => BIC.ChannelType.Media,
            _ => throw new ArgumentOutOfRangeException(nameof(ct)),
        };

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Discord.ApplicationCommandOptionType ToDiscordAppOptionType(BIS.ApplicationCommandOptionType type) => type switch
        {
            BIS.ApplicationCommandOptionType.SubCommandGroup => ApplicationCommandOptionType.SubCommandGroup,
            BIS.ApplicationCommandOptionType.SubCommand => ApplicationCommandOptionType.SubCommand,
            BIS.ApplicationCommandOptionType.User => ApplicationCommandOptionType.User,
            BIS.ApplicationCommandOptionType.String => ApplicationCommandOptionType.String,
            BIS.ApplicationCommandOptionType.Role => ApplicationCommandOptionType.Role,
            BIS.ApplicationCommandOptionType.Number => ApplicationCommandOptionType.Number,
            BIS.ApplicationCommandOptionType.Attachment => ApplicationCommandOptionType.Attachment,
            BIS.ApplicationCommandOptionType.Mentionable => ApplicationCommandOptionType.Mentionable,
            BIS.ApplicationCommandOptionType.Integer => ApplicationCommandOptionType.Integer,
            BIS.ApplicationCommandOptionType.Channel => ApplicationCommandOptionType.Channel,
            BIS.ApplicationCommandOptionType.Boolean => ApplicationCommandOptionType.Boolean,
            _ => throw new ArgumentOutOfRangeException(nameof(type)),
        };
    }
}
