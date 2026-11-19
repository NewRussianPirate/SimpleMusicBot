using System.Collections.Generic;
using BotInterface.Channels;
using BotInterface.Message;
using BotInterface.Users;

namespace MusicBotBase
{
	/// <summary>
	/// Represents a thread-safe container of unique messages for discord's servers.
	/// </summary>
	public interface IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> : IEnumerable<KeyValuePair<ulong, IMessage<TEmbed, TMsgProperties, TChannel, TUser>>>
	where TUser : IUser
	where TChannel : IChannel<TEmbed, TMsgProperties, TChannel, TUser>
	{
		bool TryGetMessage(ulong guildId, out IMessage<TEmbed, TMsgProperties, TChannel, TUser> msg);

		bool TryAddMessage(ulong guildId, IMessage<TEmbed, TMsgProperties, TChannel, TUser> msg);

		bool TryRemoveMessage(ulong guildId, out IMessage<TEmbed, TMsgProperties, TChannel, TUser> msg);

		IMessage<TEmbed, TMsgProperties, TChannel, TUser> this[ulong key] { get; set; }

		void Clear();
	}
}
