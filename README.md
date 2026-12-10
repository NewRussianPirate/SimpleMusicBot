# Simple music bot
A simple discord music bot that can play audio from local storage or some remote resouce that supported by [yt-dlp](https://github.com/yt-dlp/yt-dlp). Build with some trolling of static dispatch in mind :)

This software is not production ready, you going to use it on your own risk blah-blah-blah you already knew all of that.

## Dependencies
- [Discord.Net](https://github.com/discord-net/Discord.Net) for bot implementation;
- [FFmpeg](https://ffmpeg.org/) for audio encoding;
- [yt-dlp](https://github.com/yt-dlp/yt-dlp) for streaming audio from remote resources;
### Libs for discord's voice stuff:
- [opus](https://github.com/xiph/opus)
- [libsodium](https://github.com/jedisct1/libsodium)
- [libdave](https://github.com/discord/libdave)

## Usage
### Configuration
Bot configuration can be done via '.../'BotBin'/BotConfig/config.toml' config file.
#### Configuration sections
##### discord_bot
Global bot settings.
- token - Discord bot token. Must be specified.
- provide_external_lib_logging - Log events of bot backend implementation library.
- enable_libdave_logs - Log libdave's stuff.
##### music_bot
- ffmpeg_path - Path to the ffmpeg binary. If not specified or set to 'PATH', bot will try to find ffmpeg in 'PATH' enviroment variable.
- music_directories - (Optional) An array to directories with audio files.
- music_file_extensions - (Optional) An array with specification of audio files extensions. Default extensions: ".mp3", ".mp4", ".webm", ".opus".
##### yt-dlp
Parameters for yt-dlp interop.
- yt_dlp_path - Path to the yt-dlp binary. If not specified or set to 'PATH', bot will try to find yt-dlp in 'PATH' enviroment variable.
- extract_audio - '-x' argument.
- yt_login - '--username' argument (optional).
- yt_password - '--password' argument (optional).
- cookies_from_browser - '--cookies-from-browser' argument (optional).
- downloader - '--downloader' argument (optional).
- downloader_args - '--downloader-args' arguments list (optional).

### Slash commands
#### play-l
Play local audio files from directories, that been specified in config.
- play-l all - Add all audio files to the playlist.
- play-l select file - Add selected audio file to the playlist.
- play-l select directory - Add all audio files from selected directory to the playlist.
- play-l select album - Add audio files from selected album.
#### stop
Stop playing audio.
#### skip [number]
Skip specified number of tracks.
#### resume
Continue playing music if playlist isn't empty.
#### print-pl
Print playlist's content.
#### print-dirs
Print names and indexes of all of the directories with audio.
#### print-alb
Print names and indexes of all of music albums.
#### play-r
Play remote audio track from a web site.
- play-r single - Add 1 track to the playlist, even if link is a playlist.
- play-r -p - Extract info from all playlist's media and add every item as separate track.
- play-r -ps - Add the whole playlist as a single track.

### CLI args
- '--h' | '--help' - show help. 
- '--rc' | '--remove-commands' - Remove all commands, that was registered via command handler and exit.
- '--rcc' - Remove all client's commands and exit.

## Building from source
.net10 sdk is required.

Because Discord.Net had a problem with voice transmission in some of a nuget release, dependency added as git submodule.
1. Clone repository with submodules.
- You can define 'DISCORD_NET_DIRECT_LINKING' constant in 'DiscordNet.Include.props' for adding Discord.Net lib with "Reference Include" (for debugging stuff with an older versions of Visual Studio that doesn't support .net10). In that case you shuld build Discord.Net library first.
2. Run _'dotnet build -c Release'_.
3. Place native dependencies (libdave, opus, libsodium) in to a build directory.
