using BotInterface.Interactions;
using Discord;
using Discord.WebSocket;
using DiscordNetMusicBot.Channels;
using DiscordNetMusicBot.Guilds;
using DiscordNetMusicBot.Users;

namespace DiscordNetMusicBot.Interactions
{
	public struct DiscordNetAutocompleteInteraction : IDiscordAutocompleteInteraction<
		DiscordNetAutocompleteOption, Embed, Action<MessageProperties>, DiscordNetAutocompleteInteractionData, DiscordNetChannel,
		DiscordNetGuild, DiscordNetUser, DiscordNetGuildUser, DiscordNetVoiceChannel>
	{
		private readonly SocketAutocompleteInteraction _interaction;

		private readonly DiscordSocketClient _client;

		private static readonly Discord.AutocompleteResult[] _empty = Array.Empty<Discord.AutocompleteResult>();

		public ulong? GuildId => _interaction.GuildId;

		public ulong? ChannelId => _interaction.ChannelId;

		public DateTimeOffset CreatedAt => _interaction.CreatedAt;

		public bool HasResponded => _interaction.HasResponded;

		public ulong Id => _interaction.Id;

		public bool TryGetChannel(out DiscordNetChannel channel)
		{
			channel = default;
			if (_interaction.ChannelId == null)
				return false;
			channel = new(_interaction.Channel);
			return true;
		}

		public bool TryGetGuild(out DiscordNetGuild guild)
		{
			guild = default;
			if (_interaction.GuildId == null)
				return false;
			guild = new(_client.GetGuild(_interaction.GuildId!.Value));
			return true;
		}

		public DiscordNetUser User => new DiscordNetUser(_interaction.User);

		public bool TryGetGuildUser(out DiscordNetGuildUser guildUser)
		{
			guildUser = default;
			if (_interaction.GuildId == null)
				return false;
			guildUser = new(_interaction.User, _client.GetGuild(_interaction.GuildId!.Value).GetUser(_interaction.User.Id));
			return true;
		}

		public DiscordNetAutocompleteInteractionData Data => new DiscordNetAutocompleteInteractionData(_interaction);

		public bool DMInteraction => _interaction.IsDMInteraction;

		public Task RespondAsync(IEnumerable<BotInterface.Interactions.AutocompleteResult> autocompleteVariants)
		{
			try
			{
				var res = autocompleteVariants.Select(static n => new Discord.AutocompleteResult(n.Name, n.Value));
				return _interaction.RespondAsync(res);
			}
			catch (ArgumentOutOfRangeException)
			{
				return RespondWEmptyAsync();
			}
		}

		public Task RespondWEmptyAsync() => _interaction.RespondAsync(_empty);

		public DiscordNetAutocompleteInteraction(SocketAutocompleteInteraction interaction, DiscordSocketClient client)
		{
			_interaction = interaction;
			_client = client;
		}
	}
}
