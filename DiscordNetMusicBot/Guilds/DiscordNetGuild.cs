using BotInterface.Guilds;
using Discord;
using DiscordNetMusicBot.Channels;
using DiscordNetMusicBot.Users;

namespace DiscordNetMusicBot.Guilds
{
    public struct DiscordNetGuild : IGuild<Discord.Embed, Action<Discord.MessageProperties>, DiscordNetChannel, DiscordNetUser>
    {
        private readonly Discord.IGuild _guild;

        public string Name => _guild.Name;

        public IReadOnlyCollection<string> Roles => throw new NotImplementedException();

        public ulong Id => _guild.Id;

        IReadOnlyCollection<DiscordNetChannel> IGuild<Embed, Action<MessageProperties>, DiscordNetChannel, DiscordNetUser>.Channels =>
                throw new NotImplementedException();

        public DiscordNetGuild(Discord.IGuild guild) => _guild = guild ?? throw new ArgumentNullException(nameof(guild));
    }
}
