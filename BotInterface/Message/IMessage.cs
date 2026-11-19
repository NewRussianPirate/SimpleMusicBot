using BotInterface.Channels;
using BotInterface.Users;

namespace BotInterface.Message
{
	// IMessage instance will be almost always created via direct async request in client's code via channel.send(), channel.modify(), etc.,
	// so there is no reason to make this "hardly-static-dispatch" like with many other ifaces.

	/// <summary>
	/// Represents generic discord's message.
	/// </summary>
	public interface IMessage<TEmbed, TMsgProperties, TChannel, TUser> : IDiscordEntity
	where TUser : IUser
	where TChannel : IChannel<TEmbed, TMsgProperties, TChannel, TUser>
	{
		/// <summary>
		/// Author of the message.
		/// </summary>
		TUser Author { get; }

		/// <summary>
		/// Content of the message.
		/// </summary>
		string Content { get; }

		/// <summary>
		/// Time when message was sent.
		/// </summary>
		DateTimeOffset SendTimeStamp { get; }

		/// <summary>
		/// Time where message was edited.
		/// </summary>
		DateTimeOffset? EditTimestamp { get; }

		/// <summary>
		/// Was this message edited.
		/// </summary>
		bool IsEdited { get; }

		/// <summary>
		/// Get is this is Text To Speech message.
		/// </summary>
		bool IsTTC { get; }

		/// <summary>
		/// Get if this is a pinned message.
		/// </summary>
		bool IsPinned { get; }

		/// <summary>
		/// Get a jumplink URL to this message.
		/// </summary>
		string JumpLink { get; }

		/// <summary>
		/// Channel where message was sent.
		/// </summary>
		TChannel Channel { get; }

		/// <summary>
		/// Flags of the current message.
		/// </summary>
		uint? Flags { get; }

		/// <summary>
		/// Edit content of the message.
		/// </summary>
		Task<IMessage<TEmbed, TMsgProperties, TChannel, TUser>> ModifyMsgAsync(string content);

		/// <summary>
		/// Edit content of the message.
		/// </summary>
		Task<IMessage<TEmbed, TMsgProperties, TChannel, TUser>> ModifyMsgAsync(TEmbed embed);

		/// <summary>
		/// Edit content of the message.
		/// </summary>
		Task<IMessage<TEmbed, TMsgProperties, TChannel, TUser>> ModifyMsgAsync(string content, TEmbed embed);

		/// <summary>
		/// Edit content of the message.
		/// </summary>
		Task<IMessage<TEmbed, TMsgProperties, TChannel, TUser>> ModifyMsgAsync(TMsgProperties props);

		/// <summary>
		/// Delete the message.
		/// </summary>
		Task DeleteMsgAsync();

		/// <summary>
		/// Pin current message.
		/// </summary>
		ValueTask PinAsync();

		/// <summary>
		/// Unpin current message.
		/// </summary>
		ValueTask UnpinAsync();
	}
}
