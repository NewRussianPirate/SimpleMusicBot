using BotInterface.Interactions;
using Discord.WebSocket;

namespace DiscordNetMusicBot.Interactions
{
	public readonly struct DiscordNetAutocompleteInteractionData : IDiscordAppInteractionData<DiscordNetAutocompleteOption>
	{
		private readonly SocketAutocompleteInteraction _interaction;

		private readonly List<DiscordNetAutocompleteOption>? _options;

		public readonly string Name => _interaction.Data.CommandName;

		public readonly ulong CommandId => _interaction.Data.CommandId;

		public readonly IReadOnlyCollection<DiscordNetAutocompleteOption>? Options => _options;

		public DiscordNetAutocompleteInteractionData(SocketAutocompleteInteraction interaction)
		{
			_interaction = interaction ?? throw new ArgumentNullException(nameof(interaction));
			if (_interaction.Data.Options != null)
			{
				_options = _interaction.Data.Options.Select(n => new DiscordNetAutocompleteOption(n)).ToList();
			}
			else
				_options = null;
		}
	}
}
