using BotInterface.Attachments;
using BotInterface.Channels;
using BotInterface.Guilds;
using BotInterface.Users;

namespace BotInterface.Interactions
{
    public interface IDiscordAppInteractionData<TOption> where TOption : IDiscordInteractionOption
    {
        /// <summary>
        /// Name of the interaction.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Command id.
        /// </summary>
        ulong CommandId { get; }

        /// <summary>
        /// List of app command options if it's exists.
        /// </summary>
        IReadOnlyCollection<TOption>? Options { get; }
    }

    public interface IDiscordAppCommandInteraction<TOption, TEmbed, TMsgProperties, TInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> : IDiscordEntity
        where TOption : IDiscordInteractionOption
        where TInteractionData : IDiscordAppInteractionData<TOption>
        where TUser : IUser
        where TChannel : IChannel<TEmbed, TMsgProperties, TChannel, TUser>
        where TGuild : IGuild<TEmbed, TMsgProperties, TChannel, TUser>
        where TVoiceChannel : IVoiceChannel<TEmbed, TMsgProperties, TChannel, TUser>
        where TGuildUser : IGuildUser<TEmbed, TMsgProperties, TChannel, TVoiceChannel, TUser>
    {
        /// <summary>
        /// Get id of the server where interaction was called. Can be null if interaction is global and was called in DM.
        /// </summary>
        ulong? GuildId { get; }

        /// <summary>
        /// Get id of a channel where interaction was called. Null if interaction wasn't called on a channel.
        /// </summary>
        ulong? ChannelId { get; }

        /// <summary>
        /// Get channel where interaction was called.
	    /// </summary>
        bool TryGetChannel(out TChannel? channel);

        /// <summary>
        /// Get guild where interaction was called. False if interaction wasn't called on server.
	    /// </summary>
        bool TryGetGuild(out TGuild? guild);

        /// <summary>
        /// User who triggered an interaction.
	    /// </summary>
		TUser User { get; }

        /// <summary>
        /// Get guild user who triggered an interaction. False if interaction wasn't triggered in guild.
	    /// </summary>
        bool TryGetGuildUser(out TGuildUser? user);

        /// <summary>
        /// Interaction's data.
        /// </summary>
        TInteractionData Data { get; }

        /// <summary>
        /// When interaction was created.
        /// </summary>
        DateTimeOffset CreatedAt { get; }

        /// <summary>
        /// Was interaction responded.
        /// </summary>
        bool HasResponded { get; }
    }

    public interface IDiscordSlashCommandInteraction<TOption, TEmbed, TMsgProperties, TInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel> :
        IDiscordAppCommandInteraction<TOption, TEmbed, TMsgProperties, TInteractionData, TChannel, TGuild, TUser, TGuildUser, TVoiceChannel>
        where TOption : ISlashCommandAppInteractionOption<TOption>
        where TInteractionData : IDiscordAppInteractionData<TOption>
        where TUser : IUser
        where TChannel : IChannel<TEmbed, TMsgProperties, TChannel, TUser>
        where TGuild : IGuild<TEmbed, TMsgProperties, TChannel, TUser>
        where TVoiceChannel : IVoiceChannel<TEmbed, TMsgProperties, TChannel, TUser>
        where TGuildUser : IGuildUser<TEmbed, TMsgProperties, TChannel, TVoiceChannel, TUser>
    {
        Task RespondAsync(string message, TEmbed? embed = default, bool ephemeral = false);

        Task RespondWithFileAsync(string message, FileAttachment attachment, TEmbed? embed = default, bool ephemeral = false);

        Task RespondWithFilesAsync(string message, FileAttachment[] attachments, TEmbed? embed = default, bool ephemeral = false);

        Task RespondWithFilesAsync(string message, IEnumerable<FileAttachment> attachments, TEmbed? embed = default, bool ephemeral = false);

        Task DeferAsync(bool ephemeral = false);

        Task RespondAsync(TEmbed embed, bool ephemeral = false);

        Task ModifyRespondAsync(string msg);

        Task ModifyRespondAsync(TEmbed embed);

        Task ModifyRespondAsync(string msg, TEmbed embed);

        Task ModifyRespondAsync(TMsgProperties properties);
    }
}
