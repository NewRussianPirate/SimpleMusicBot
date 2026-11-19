namespace BotInterface.Interactions
{
	public interface IDeferMsgPropertiesCreator<TMsgProperties, TEmbed>
	{
		TMsgProperties Create(string mgs);

		TMsgProperties Create(TEmbed embed);

		TMsgProperties Create(string msg, TEmbed embed);
	}
}
