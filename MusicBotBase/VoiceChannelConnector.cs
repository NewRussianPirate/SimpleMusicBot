using System;
using System.Threading.Tasks;
using BotInterface.Audio;
using BotInterface.Channels;
using BotInterface.SoundPlayer;
using BotInterface.Users;

namespace MusicBotBase
{
	/// <summary>
	/// A helper methods for playing music in voice channels.
	/// </summary>
	public static class VoiceChannelConnectorHelper<TEmbed, TMsgProps, TChannel, TVoiceChannel, TUser>
	where TChannel : IChannel<TEmbed, TMsgProps, TChannel, TUser>
	where TVoiceChannel : IVoiceChannel<TEmbed, TMsgProps, TChannel, TUser>
	where TUser : IUser
	{
		/// <summary>
		/// Connect to the voice channel and play audio with <see cref="IAsyncSoundPlayer"/>.
		/// </summary>
		public static async Task ConnectToVCAndPlayAsync(IAsyncSoundPlayer player, TVoiceChannel vc, Func<ITrack, ValueTask>? onNewTrackAsyncCallback = null)
		{
			var audioClient = await vc.ConnectAsync(false, true);
			var outputAudioStream = await audioClient.CreateRawDataStreamAsync(AudioAppType.Music);

			try
			{
				await player.PlayAsync(outputAudioStream, onNewTrackAsyncCallback);
			}
			catch
			{
				await player.StopAsync();
				throw;
			}
			finally
			{
				await outputAudioStream.FlushAsync();
				outputAudioStream.Dispose();
				await audioClient.DisconnectAsync();
				audioClient.Dispose();
			}

		}
	}
}
