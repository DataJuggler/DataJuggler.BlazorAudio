

#region using statements

using DataJuggler.UltimateHelper;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

#endregion

namespace DataJuggler.BlazorAudio
{

    #region class BlazorJSBridge
    /// <summary>
    /// This class is used to communicate with the BlazorJSInterop.js file, which plays the audio in the browser.
    /// </summary>
    public class BlazorJSBridge
    {
        
        #region Private Variables
        private const string ScriptPath = "./_content/DataJuggler.BlazorAudio/BlazorJSInterop.js";
        #endregion
        
        #region Methods
            
            #region Attach(IJSRuntime jsRuntime, ElementReference audioElement, DotNetObjectReference<BlazorAudioPlayer> audioPlayer)
            /// <summary>
            /// This method loads the JavaScript file, and connects the audio element to the BlazorAudioPlayer
            /// </summary>
            public async static Task<bool> Attach(IJSRuntime jsRuntime, ElementReference audioElement, DotNetObjectReference<BlazorAudioPlayer> audioPlayer)
            {
                // initial value
                bool attached = false;
                
                try
                {
                    // Load the JavaScript file, so the host project does not need a script tag
                    await jsRuntime.InvokeAsync<IJSObjectReference>("import", ScriptPath);
                    
                    // Connect the audio element
                    await jsRuntime.InvokeVoidAsync("BlazorAudioFunctions.Attach", audioElement, audioPlayer);
                    
                    // set to true
                    attached = true;
                }
                catch (Exception error)
                {
                    // for debugging only
                    DebugHelper.WriteDebugError("Attach", "BlazorJSBridge", error);
                }
                
                // return value
                return attached;
            }
            #endregion
            
            #region Detach(IJSRuntime jsRuntime, ElementReference audioElement)
            /// <summary>
            /// This method stops the audio and disconnects the audio element
            /// </summary>
            public async static Task Detach(IJSRuntime jsRuntime, ElementReference audioElement)
            {
                try
                {
                    // Disconnect the audio element
                    await jsRuntime.InvokeVoidAsync("BlazorAudioFunctions.Detach", audioElement);
                }
                catch (Exception error)
                {
                    // This is expected if the visitor closed the page
                    DebugHelper.WriteDebugError("Detach", "BlazorJSBridge", error);
                }
            }
            #endregion
            
            #region Load(IJSRuntime jsRuntime, ElementReference audioElement, string url)
            /// <summary>
            /// This method sets the sound to play
            /// </summary>
            public async static Task Load(IJSRuntime jsRuntime, ElementReference audioElement, string url)
            {
                try
                {
                    // Load the sound
                    await jsRuntime.InvokeVoidAsync("BlazorAudioFunctions.Load", audioElement, url);
                }
                catch (Exception error)
                {
                    // for debugging only
                    DebugHelper.WriteDebugError("Load", "BlazorJSBridge", error);
                }
            }
            #endregion
            
            #region Pause(IJSRuntime jsRuntime, ElementReference audioElement)
            /// <summary>
            /// This method pauses the audio
            /// </summary>
            public async static Task Pause(IJSRuntime jsRuntime, ElementReference audioElement)
            {
                try
                {
                    // Pause
                    await jsRuntime.InvokeVoidAsync("BlazorAudioFunctions.Pause", audioElement);
                }
                catch (Exception error)
                {
                    // for debugging only
                    DebugHelper.WriteDebugError("Pause", "BlazorJSBridge", error);
                }
            }
            #endregion
            
            #region Play(IJSRuntime jsRuntime, ElementReference audioElement)
            /// <summary>
            /// This method plays the audio. Returns false if the browser could not play it.
            /// </summary>
            public async static Task<bool> Play(IJSRuntime jsRuntime, ElementReference audioElement)
            {
                // initial value
                bool played = false;
                
                try
                {
                    // Play
                    played = await jsRuntime.InvokeAsync<bool>("BlazorAudioFunctions.Play", audioElement);
                }
                catch (Exception error)
                {
                    // for debugging only
                    DebugHelper.WriteDebugError("Play", "BlazorJSBridge", error);
                }
                
                // return value
                return played;
            }
            #endregion
            
        #endregion
        
    }
    #endregion

}
