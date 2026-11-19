namespace BotInterface.SlashCommands
{
    public class BotSlashCommandOption
    {
        public string Name { get; protected set; }

        public string Description { get; protected set; }

        public ApplicationCommandOptionType Type { get; protected set; }

        public bool Autocomplete { get; protected set; }

        public bool Required { get; protected set; }

        public BotSlashCommandOption[]? Options { get; protected set; }

        public BotSlashCommandOption(string name, string description, ApplicationCommandOptionType type, bool autocomplete, bool required,
                BotSlashCommandOption[]? options = null)
        {
            Name = name;
            Description = description;
            Type = type;
            Autocomplete = autocomplete;
            Required = required;
            Options = options;
        }
    }
}
