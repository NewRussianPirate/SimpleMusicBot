namespace BotInterface.Roles
{
	/// <summary>
	/// Represents a generic discord role.
	/// </summary>
	public interface IRole : IEquatable<IRole>, IDiscordEntity
	{
		string Name { get; }

		RoleColors Colors { get; }

		string? Icon { get; }

		bool IsMentionable { get; }
	}

	/// <summary>
	/// Represents colors of a guild's role.
	/// </summary>
	public readonly record struct RoleColors
	{
		public readonly Color PrimaryColor;

		public readonly Color? SecondaryColor;

		public readonly Color? TertiaryColor;

		public RoleColors(uint primaryColor, uint? secondaryColor = null, uint? tertiaryColor = null)
		{
			PrimaryColor = primaryColor;
			SecondaryColor = secondaryColor;
			TertiaryColor = tertiaryColor;
		}
	}
}
