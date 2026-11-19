using BotInterface.Users;
using Discord;
using DiscordNetMusicBot.Channels;

namespace DiscordNetMusicBot.Users
{
	public readonly struct DiscordNetGuildUser : IGuildUser<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetVoiceChannel, DiscordNetUser>
	{
		private readonly Discord.IUser _user;
		private readonly Discord.IGuildUser _guildUser;

		public DiscordNetUser User => new DiscordNetUser(_user);

		public string GuildNickname => _guildUser.Nickname;

		public IReadOnlyCollection<ulong> RoleIds => _guildUser.RoleIds;

		public ulong Id => _guildUser.Id;

		public bool TryGetCurrentVoiceChannel(out DiscordNetVoiceChannel channel)
		{
			channel = default;
			if (_guildUser.VoiceChannel == null)
				return false;
			else
			{
				channel = new DiscordNetVoiceChannel(_guildUser.VoiceChannel);
				return true;
			}
		}

		public DiscordNetGuildUser(Discord.IUser user, Discord.IGuildUser guildUser)
		{
			_user = user ?? throw new ArgumentNullException(nameof(user));
			_guildUser = guildUser ?? throw new ArgumentNullException(nameof(guildUser));
		}
	}
}
