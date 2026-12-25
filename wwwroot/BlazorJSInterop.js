// This file plays the audio in the visitor's browser. BlazorJSBridge.cs calls these functions.
// Each function is passed the audio element to use, so more than one player can be on a page.

window.BlazorAudioFunctions =
{
    Attach: function (audioPlayer, dotNetPlayer)
    {
        // the last whole second sent to Blazor
        var lastSecond = -1;

        // This method sends a message to the BlazorAudioPlayer
        var notify = function (methodName, value)
        {
            // the page may have been closed, so ignore any errors
            dotNetPlayer.invokeMethodAsync(methodName, value).catch(function () { });
        };

        audioPlayer.ondurationchange = function ()
        {
            // if the duration is known
            if (isFinite(audioPlayer.duration))
            {
                notify("DurationChanged", audioPlayer.duration);
            }
        };

        audioPlayer.ontimeupdate = function ()
        {
            // get the current second
            var second = Math.floor(audioPlayer.currentTime);

            // only send this once per second
            if (second !== lastSecond)
            {
                // store
                lastSecond = second;

                notify("TimeChanged", audioPlayer.currentTime);
            }
        };

        audioPlayer.onplaying = function () { notify("PlayingChanged", true); };
        audioPlayer.onpause = function () { notify("PlayingChanged", false); };
        audioPlayer.onended = function () { notify("AudioEnded", true); };

        // Some phones will not play a sound until the player has been loaded by a tap or click
        document.addEventListener("click", function ()
        {
            // if not playing or paused part way through
            if ((audioPlayer.paused) && (audioPlayer.currentTime === 0) && (audioPlayer.src))
            {
                audioPlayer.load();
            }
        }, { once: true });
    },
    Detach: function (audioPlayer)
    {
        // stop sending messages
        audioPlayer.ondurationchange = null;
        audioPlayer.ontimeupdate = null;
        audioPlayer.onplaying = null;
        audioPlayer.onpause = null;
        audioPlayer.onended = null;

        // stop the sound
        audioPlayer.pause();
    },
    Load: function (audioPlayer, url)
    {
        // stop the current sound
        audioPlayer.pause();

        // set the new sound
        audioPlayer.src = url;
    },
    Play: async function (audioPlayer)
    {
        // initial value
        var played = false;

        try
        {
            // Start playing
            await audioPlayer.play();

            // set to true
            played = true;
        }
        catch (err)
        {
            // The file was not found, or the browser blocked the sound
            console.warn("BlazorAudioPlayer could not play " + audioPlayer.src + ". " + err.message);
        }

        // return value
        return played;
    },
    Pause: function (audioPlayer)
    {
        audioPlayer.pause();
    }
};
