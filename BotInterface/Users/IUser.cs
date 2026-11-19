namespace BotInterface.Users
{
	/// <summary>
	/// Represents discord's basic user entity.
	/// </summary>
	public interface IUser : IDiscordEntity
	{
		/// <summary>
		/// An user's name.
		/// </summary>
		string Name { get; }

		/// <summary>
		/// Link to the user's discord avatar.
		/// </summary>
		string AvatarUrl { get; }

		/// <summary>
		/// Defines is user a bot or not.
		/// </summary>
		bool IsBot { get; }

		/// <summary>
		/// Defines is user a webhook or not.
		/// </summary>
		bool IsWebhook { get; }
	}
}
