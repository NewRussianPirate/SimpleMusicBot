namespace BotInterface.SlashCommands
{
    /// <summary>
    /// Discord's <see href="https://docs.discord.com/developers/interactions/application-commands#application-command-object-application-command-option-type">
    /// application command option type.</see>
    /// </summary>
    public enum ApplicationCommandOptionType : byte
    {
        SubCommand,
        SubCommandGroup,
        String,
        Integer,
        Boolean,
        User,
        Channel,
        Role,
        Mentionable,
        Number,
        Attachment
    }
}
