using BotInterface.Interactions;
using Discord;
using Discord.WebSocket;
using DiscordNetMusicBot.Channels;
using DiscordNetMusicBot.Guilds;
using DiscordNetMusicBot.Users;

namespace DiscordNetMusicBot.Interactions
{
	public struct DiscordNetSlashCommandInteraction : IDiscordSlashCommandInteraction<DiscordNetSlashCmdInteractionOption, Embed, Action<MessageProperties>,
		DiscordNetSlashCommandInteractionData, DiscordNetChannel, DiscordNetGuild, DiscordNetUser, DiscordNetGuildUser, DiscordNetVoiceChannel>
	{
		private readonly SocketSlashCommand _cmd;

		private readonly DiscordSocketClient _client;

		public ulong? GuildId => _cmd.GuildId;

		public ulong? ChannelId => _cmd.ChannelId;

		public DiscordNetUser User => new DiscordNetUser(_cmd.User);

		public DiscordNetSlashCommandInteractionData Data => new DiscordNetSlashCommandInteractionData(_cmd.Data);

		public DateTimeOffset CreatedAt => _cmd.CreatedAt;

		public bool HasResponded => _cmd.HasResponded;

		public ulong Id => _cmd.Id;

		public Task DeferAsync(bool ephemeral = false) => _cmd.DeferAsync(ephemeral: ephemeral);

		public Task ModifyRespondAsync(string msg) => _cmd.ModifyOriginalResponseAsync(m => m.Content = msg);

		public Task ModifyRespondAsync(Embed embed) => _cmd.ModifyOriginalResponseAsync(m => m.Embed = embed);

		public Task ModifyRespondAsync(string msg, Embed embed) => _cmd.ModifyOriginalResponseAsync(m =>
		{
			m.Content = msg;
			m.Embed = embed;
		});

		public Task ModifyRespondAsync(Action<MessageProperties> properties) => _cmd.ModifyOriginalResponseAsync(properties);

		public Task RespondAsync(string message, Embed? embed = null, bool ephemeral = false) => _cmd.RespondAsync(message, embed: embed, ephemeral: ephemeral);

		public Task RespondAsync(Embed embed, bool ephemeral = false) => _cmd.RespondAsync(embed: embed, ephemeral: true);

		public bool TryGetChannel(out DiscordNetChannel channel)
		{
			channel = default;
			if (_cmd.Channel == null)
				return false;
			channel = new(_cmd.Channel);
			return true;
		}

		public bool TryGetGuild(out DiscordNetGuild guild)
		{
			guild = default;
			if (_cmd.GuildId == null)
				return false;
			guild = new(_client.GetGuild(_cmd.GuildId!.Value));
			return true;
		}

		public bool TryGetGuildUser(out DiscordNetGuildUser user)
		{
			user = default;
			if (_cmd.GuildId == null)
				return false;
			user = new(_cmd.User, _client.GetGuild(_cmd.GuildId!.Value).GetUser(_cmd.User.Id));
			return true;
		}

		private static Discord.FileAttachment CreateAttachment(BotInterface.Attachments.FileAttachment attachment) =>
			new(attachment.File, attachment.FileName, string.Empty, attachment.Spoiler);

		private static Discord.FileAttachment[] CreateAttachments(BotInterface.Attachments.FileAttachment[] attachments)
		{
			var res = new Discord.FileAttachment[attachments.Length];
			for (int i = 0; i < attachments.Length; i++)
				res[i] = CreateAttachment(attachments[i]);
			return res;
		}

		private static IEnumerable<Discord.FileAttachment> CreateAttachments(IEnumerable<BotInterface.Attachments.FileAttachment> attachments) =>
			attachments.Select(n => CreateAttachment(n));

		public Task RespondWithFileAsync(string message, BotInterface.Attachments.FileAttachment attachment, Embed? embed = null, bool ephemeral = false)
			=> _cmd.RespondWithFileAsync(text: message, embed: embed, ephemeral: ephemeral, attachment: CreateAttachment(attachment));

		public Task RespondWithFilesAsync(string message, BotInterface.Attachments.FileAttachment[] attachments, Embed? embed = null, bool ephemeral = false)
			=> _cmd.RespondWithFilesAsync(text: message, embed: embed, ephemeral: ephemeral, attachments: CreateAttachments(attachments));

		public Task RespondWithFilesAsync(string message, IEnumerable<BotInterface.Attachments.FileAttachment> attachments, Embed? embed = null, bool ephemeral = false)
			=> _cmd.RespondWithFilesAsync(text: message, embed: embed, ephemeral: ephemeral, attachments: CreateAttachments(attachments));

		public DiscordNetSlashCommandInteraction(DiscordSocketClient client, SocketSlashCommand cmd)
		{
			_client = client ?? throw new ArgumentNullException(nameof(client));
			_cmd = cmd ?? throw new ArgumentNullException(nameof(cmd));
		}
	}
}
