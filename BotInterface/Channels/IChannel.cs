using BotInterface.Message;
using BotInterface.Users;

namespace BotInterface.Channels
{
	/// <summary>
	/// Represents discord's basic channel entity.
	/// </summary>
	public interface IChannel<TEmbed, TMsgProperties, TChannel, TUser> : IDiscordEntity
	where TUser : IUser
	where TChannel : IChannel<TEmbed, TMsgProperties, TChannel, TUser>
	{
		/// <summary>
		/// Get current channel type.
		/// </summary>
		ChannelType Type { get; }

		/// <summary>
		/// Get the name of the current channel.
		/// </summary>
		string ChannelName { get; }

		/// <summary>
		/// Send a message to the current channel.
		/// </summary>
		Task<IMessage<TEmbed, TMsgProperties, TChannel, TUser>> SendMsgAsync(string msg, TEmbed? embed = default);

		/// <summary>
		/// Send a message to the current channel.
		/// </summary>
		Task<IMessage<TEmbed, TMsgProperties, TChannel, TUser>> SendMsgAsync(TEmbed embed);

		/// <summary>
		/// Modify an existed message on the current channel.
		/// </summary>
		Task<IMessage<TEmbed, TMsgProperties, TChannel, TUser>> ModifyMsgAsync(ulong msgId, string message, TEmbed? embed = default);

		/// <summary>
		/// Modify an existed message on the current channel.
		/// </summary>
		Task<IMessage<TEmbed, TMsgProperties, TChannel, TUser>> ModifyMsgAsync(ulong msgId, TMsgProperties msgProperties);

		/// <summary>
		/// Delete a message by specified id.
		/// </summary>
		/// <param name="msgId">Id of the message.</param>
		Task DeleteMsgAsync(ulong msgId);
	}
}
