using BotInterface.Audio;
using BotInterface.Users;

namespace BotInterface.Channels
{
    public interface IVoiceChannel<TEmbed, TMsgProperties, TChannel, TUser> : IChannel<TEmbed, TMsgProperties, TChannel, TUser>
    where TUser : IUser
    where TChannel : IChannel<TEmbed, TMsgProperties, TChannel, TUser>
    {
        Task<IAudioClient> ConnectAsync(bool selfMute = false, bool selfDeaf = false);
    }
}
