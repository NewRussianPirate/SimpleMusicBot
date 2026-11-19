namespace BotInterface.SlashCommands
{
	public interface IBotSlashCommandParameter
	{
		public ApplicationCommandOptionType CommandOptionType { get; }

		public string ParameterName { get; }

		public void OnSlashCommandBuild();

		public ValueTask OnCmdParamDispatchAsync(object args);
	}
}
