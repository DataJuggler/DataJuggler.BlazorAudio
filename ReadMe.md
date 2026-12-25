This project is designed to play audio for a Blazor project.

The audio is played by the browser, so the audio files must be in your wwwroot folder.
You can use a url or a full path:

    AudioPlayer.SetAudioUrl("Sounds/Success1.mp3");
    AudioPlayer.PlayOrPause();

# Updates

12.25.2026: Version 11.1.0 plays the audio in the browser, instead of on the server with NAudio.
Before this, a site only had sound if the server and the browser were the same computer, and
servers without a sound card had an error. Audio files must now be in the wwwroot folder.
The AudioPlayer class was removed, and DataJuggler.AudioTools is no longer needed.

11.14.2026: This project has been updated to .NET 11

11.1.2026: DataJuggler.Blazor.Components had to be updated due to a vulnerability in
System.Security.Cryptography.Pkcs.

6.16.2026: This project has been updated for .NET 10.
Also some new properties to make this applear invisible

    <BlazorAudioPlayer Name="AudioPlayer" Parent="this" Visible="false"></BlazorAudioPlayer>

New method: Set ImageUrl 

    // Change Audio
	AudioPlayer.SetImageUrl(path);

I am using this to play sounds for a game. This is all new code so use at your own risk for now.
Let me know if it works.


