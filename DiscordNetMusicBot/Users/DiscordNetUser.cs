using BotInterface.Users;

namespace DiscordNetMusicBot.Users
{
    public readonly struct DiscordNetUser : IUser
    {
        private readonly Discord.IUser _user;

        public readonly string Name => _user.Username;

        public readonly string AvatarUrl => _user.GetAvatarUrl();

        public readonly bool IsBot => _user.IsBot;

        public readonly bool IsWebhook => _user.IsWebhook;

        public readonly ulong Id => _user.Id;

        public DiscordNetUser(Discord.IUser user) => _user = user ?? throw new ArgumentNullException(nameof(user));
    }
}
