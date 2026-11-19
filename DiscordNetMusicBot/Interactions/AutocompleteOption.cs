using System.Runtime.CompilerServices;
using BotInterface.Interactions;

namespace DiscordNetMusicBot.Interactions
{
	public readonly struct DiscordNetAutocompleteOption : IAutocompleteOption
	{
		private readonly Discord.AutocompleteOption _autocompleteOption;

		public readonly bool Focused => _autocompleteOption.Focused;

		public readonly string Name => _autocompleteOption.Name;

		public readonly object Value => _autocompleteOption.Value;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public DiscordNetAutocompleteOption(Discord.AutocompleteOption option) =>
			_autocompleteOption = option ?? throw new ArgumentNullException(nameof(option));
	}
}
