using System;
using System.Threading.Tasks;
using BotInterface.SlashCommands;
using BotInterface.Interactions;
using Microsoft.Extensions.Logging;
using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Users;

namespace MusicBotBase.SlashCommands
{
    public sealed record StopSlashCommandData : BotSlashCommandData
    {
        public StopSlashCommandData() :
            base(SlashCommandType.Guild, "stop", "Stop playing music.", false)
        { }
    }

    public sealed class StopCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
        TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> :

        SlashCommandDispatcher<TMusicBot, TEmbedBuilder, TSlashInteraction, TAutocompleteInteraction, TSlashInteractionOption, TAutocompOption,
        TEmbed, TMsgProperties, TInteractionData, TAutocompInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>

        where TEmbedBuilder : IEmbedBuilder<TEmbed>
        where TMusicBot : MusicBot<TMsgProperties, TEmbed, TEmbedBuilder>
        where TSlashInteractionOption : ISlashCommandAppInteractionOption<TSlashInteractionOption>
        where TAutocompOption : IAutocompleteOption
        where TInteractionData : IDiscordAppInteractionData<TSlashInteractionOption>
        where TAutocompInteractionData : IDiscordAppInteractionData<TAutocompOption>
        where TChannel : IChannel<TEmbed, TMsgProperties, TChannel, TUser>
        where TGuild : IGuild<TEmbed, TMsgProperties, TChannel, TUser>
        where TUser : IUser
        where TVoiceChannel : IVoiceChannel<TEmbed, TMsgProperties, TChannel, TUser>
        where TGuildUser : IGuildUser<TEmbed, TMsgProperties, TChannel, TVoiceChannel, TUser>
        where TSlashInteraction : IDiscordSlashCommandInteraction<TSlashInteractionOption, TEmbed, TMsgProperties, TInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>
        where TAutocompleteInteraction : IDiscordAutocompleteInteraction<TAutocompOption, TEmbed, TMsgProperties, TAutocompInteractionData, TChannel,
            TGuild, TUser, TGuildUser, TVoiceChannel>
    {
        private readonly ILogger _logger;

        public override ValueTask DispatchAutocompleteInteractionAsync(TMusicBot bot, TAutocompleteInteraction interaction)
            => default;

        public async override ValueTask DispatchSlashCommandInteractionAsync(TMusicBot bot, TSlashInteraction interaction)
        {
            if (interaction.GuildId == null)
            {
                await interaction.RespondAsync("The command was not executed on the server.", ephemeral: true);
                return;
            }

            if (!bot.SoundPlayers.TryGetValue(interaction.GuildId!.Value, out var player))
            {
                // This should never happen btw
                await interaction.RespondAsync("Failed to access sound player.");
                _logger.LogError($"Failed to get sound player related to guild {interaction.GuildId!.Value}.");
                return;
            }

            try
            {
                await interaction.DeferAsync(ephemeral: true);
                var lastTrack = await player.StopAsync();
                if (lastTrack != null)
                    await interaction.ModifyRespondAsync($"Player stopped. Last track is {lastTrack}.");
                else
                    await interaction.ModifyRespondAsync($"Player isn't play anything.");
            }
            catch (Exception e)
            {
                await interaction.ModifyRespondAsync($"Failed to stop sound player for some reason... Exception is {e.GetType()}.");
                _logger.LogError($"Failed to execute player.StopAsync(). Exception: {e}");
            }
        }


        public StopCommandDispatcher(IBotSlashCommand cmd, ILogger logger) : base(cmd)
            => _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
}
