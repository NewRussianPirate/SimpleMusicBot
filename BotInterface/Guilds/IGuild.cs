using BotInterface.Channels;
using BotInterface.Users;

namespace BotInterface.Guilds
{
	public interface IGuild<TEmbed, TMsgProperties, TChannel, TUser> : IDiscordEntity
		where TUser : IUser
		where TChannel : IChannel<TEmbed, TMsgProperties, TChannel, TUser>
	{
		string Name { get; }

		IReadOnlyCollection<TChannel> Channels { get; }
	}
}
