using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Users;

namespace BotInterface.Interactions
{
    public interface IDiscordAutocompleteInteraction<TOption, TEmbed, TMsgProperties, TInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> :
        IDiscordAppCommandInteraction<TOption, TEmbed, TMsgProperties, TInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>
        where TOption : IAutocompleteOption
        where TInteractionData : IDiscordAppInteractionData<TOption>
        where TUser : IUser
        where TChannel : IChannel<TEmbed, TMsgProperties, TChannel, TUser>
        where TGuild : IGuild<TEmbed, TMsgProperties, TChannel, TUser>
        where TVoiceChannel : IVoiceChannel<TEmbed, TMsgProperties, TChannel, TUser>
        where TGuildUser : IGuildUser<TEmbed, TMsgProperties, TChannel, TVoiceChannel, TUser>
    {
        /// <summary>
        /// Respond to an interaction with <see cref="AutocompleteResult"/> variants.
        /// </summary>
        Task RespondAsync(IEnumerable<AutocompleteResult> autocompleteVariants);

        /// <summary>
        /// Respond to autocomplete interaction with an empty Autocomplete enumerable.
        /// </summary>
        Task RespondWEmptyAsync();
    }
}
