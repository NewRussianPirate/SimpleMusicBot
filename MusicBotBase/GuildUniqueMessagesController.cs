using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using BotInterface.Channels;
using BotInterface.Message;
using BotInterface.Users;

namespace MusicBotBase
{
	/// <summary>
	/// Implementation of <see cref="IGuildUniqueMessagesController{TEmbed, TMsgProperties, TChannel, TUser}"/> that used a <see cref="ConcurrentDictionary{TKey, TValue}"/>
	/// under the hood.
	/// </summary>
	public sealed class GuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser> : IGuildUniqueMessagesController<TEmbed, TMsgProperties, TChannel, TUser>
	where TUser : IUser
	where TChannel : IChannel<TEmbed, TMsgProperties, TChannel, TUser>
	{
		private readonly ConcurrentDictionary<ulong, IMessage<TEmbed, TMsgProperties, TChannel, TUser>> _msgs = new();

		public IMessage<TEmbed, TMsgProperties, TChannel, TUser> this[ulong key]
		{
			get => _msgs[key];
			set => _msgs[key] = value;
		}

		public void Clear() => _msgs.Clear();

		public IEnumerator<KeyValuePair<ulong, IMessage<TEmbed, TMsgProperties, TChannel, TUser>>> GetEnumerator() =>
			_msgs.GetEnumerator();

		public bool TryAddMessage(ulong guildId, IMessage<TEmbed, TMsgProperties, TChannel, TUser> msg) => _msgs.TryAdd(guildId, msg);

		public bool TryGetMessage(ulong guildId, out IMessage<TEmbed, TMsgProperties, TChannel, TUser> msg) => _msgs.TryGetValue(guildId, out msg);

		public bool TryRemoveMessage(ulong guildId, out IMessage<TEmbed, TMsgProperties, TChannel, TUser> msg) => _msgs.TryRemove(guildId, out msg);

		IEnumerator IEnumerable.GetEnumerator() => _msgs.GetEnumerator();
	}
}
