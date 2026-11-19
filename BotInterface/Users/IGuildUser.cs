using BotInterface.Channels;

namespace BotInterface.Users
{
	public interface IGuildUser<TEmbed, TMsgProperties, TChannel, TVoiceChannel, TUser> : IDiscordEntity where TUser : IUser
		where TVoiceChannel : IVoiceChannel<TEmbed, TMsgProperties, TChannel, TUser>
		where TChannel : IChannel<TEmbed, TMsgProperties, TChannel, TUser>
	{
		/// <summary>
		/// Discord user itself.
		/// </summary>
		TUser User { get; }

		/// <summary>
		/// Nickname of the user on current guild.
		/// </summary>
		string GuildNickname { get; }

		/// <summary>
		/// Roles of the user on the current server.
		/// </summary>
		IReadOnlyCollection<ulong> RoleIds { get; }

		/// <summary>
		/// Get the voice channel where user in. False if user isn't connected to any voice channel.
		/// </summary>
		bool TryGetCurrentVoiceChannel(out TVoiceChannel channel);
	}
}
