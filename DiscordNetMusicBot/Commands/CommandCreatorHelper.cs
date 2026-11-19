using Discord;
using DiscordNetMusicBot.Utility;
using BAS = BotInterface.SlashCommands;

namespace DiscordNetMusicBot.Commands
{
    internal static class CommandCreatorHelper
    {
        private static SlashCommandOptionBuilder UnpackOptions(BAS.BotSlashCommandOption option, SlashCommandOptionBuilder builder)
        {
            builder.WithName(option.Name).WithType(BotAbstractionsEnumConverter.ToDiscordAppOptionType(option.Type)).WithDescription(option.Description).
                WithRequired(option.Required).WithAutocomplete(option.Autocomplete);
            if (option.Options != null)
            {
                foreach (var op in option.Options)
                {
                    var opBuilder = new SlashCommandOptionBuilder();
                    UnpackOptions(op, opBuilder);
                    builder.AddOption(opBuilder);
                }
            }
            return builder!;
        }

        internal static ApplicationCommandProperties CreateAppCommandProperties(BAS.BotSlashCommandData cmdData)
        {
            var builder = new SlashCommandBuilder();
            builder.WithName(cmdData.CommandName)
            .WithDescription(cmdData.Description)
            .WithNsfw(cmdData.Nsfw);
            if (cmdData.Options == null)
                return builder.Build();
            SlashCommandOptionBuilder[] optionBuilders = new SlashCommandOptionBuilder[cmdData.Options.Length];
            for (int i = 0; i < cmdData.Options.Length; i++)
            {
                optionBuilders[i] = new();
                optionBuilders[i] = UnpackOptions(cmdData.Options[i], optionBuilders[i]);
            }
            builder.AddOptions(optionBuilders);
            // TODO: Fix error here
            return builder.Build();
        }
    }
}
