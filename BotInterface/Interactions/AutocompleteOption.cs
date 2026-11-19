using BotInterface.SlashCommands;

namespace BotInterface.Interactions
{
	public interface IAutocompleteOption : IDiscordInteractionOption
	{
		bool Focused { get; }
	}

	public readonly struct AutocompleteOption : IAutocompleteOption
	{
		public readonly bool Focused { get; init; }

		public ApplicationCommandOptionType Type { get; init; }

		public string Name { get; init; }

		public object Value { get; init; }

		public AutocompleteOption(ApplicationCommandOptionType type, string name, object value, bool focused)
		{
			if (string.IsNullOrEmpty(name))
				throw new ArgumentException(nameof(name));

			Type = type;
			Name = name;
			Value = value; //?? throw new ArgumentNullException(nameof(value));
			Focused = focused;
		}
	}
}
