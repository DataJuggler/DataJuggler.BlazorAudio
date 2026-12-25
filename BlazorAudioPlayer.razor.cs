

#region using statements

using DataJuggler.Blazor.Components;
using DataJuggler.Blazor.Components.Interfaces;
using DataJuggler.UltimateHelper;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

#endregion

namespace DataJuggler.BlazorAudio
{

    #region class BlazorAudioPlayer
    /// <summary>
    /// This class is used to play audios and provide information on what button was clicked,
    /// so audio play time can be determined.
    /// </summary>
    public partial class BlazorAudioPlayer : IBlazorComponent, IAsyncDisposable
    {
        
        #region Private Variables
        private bool allowContextMenu;
        private bool allowDownloads;
        private string audioDuration;
        private ElementReference audioElement;
        private string audioUrl;
        private bool attached;
        private string contextMenuInfo;
        private string controlsList;
        private string displayTime;
        private TimeSpan duration;
        private string graphBackgroundStyle;
        private double graphHeight;
        private string graphHeightStyle;
        private string graphStyle;        
        private IJSRuntime jsRuntime;
        private bool loadPending;
        private string name;
        private TimeSpan currentTime;
        private IBlazorComponentParent parent;
        private DotNetObjectReference<BlazorAudioPlayer> playerReference;
        private bool playing;
        private bool playPending;
        private bool showControlsContainer;
        private double percentComplete;
        private string transitionDuration;
        private string progressDisplay;
        private bool visible;
        private string display;
        #endregion
        
        #region Constructor
        /// <summary>
        /// Create a new instance of a BlazorAudioPlayer object.
        /// </summary>
        public BlazorAudioPlayer()
        {
            // Perform initializations for this object
            Init();
        }
        #endregion
        
        #region Events
            
            #region AudioEnded(bool ended)
            /// <summary>
            /// This event is fired by the browser when the audio finishes
            /// </summary>
            [JSInvokable]
            public void AudioEnded(bool ended)
            {
                // No longer playing
                Playing = false;

                // hide the progressbar
                ProgressDisplay = "none";

                // Reset to 0
                PercentComplete = 0;
                CurrentTime = TimeSpan.Zero;
                DisplayTime = TimeHelper.FormatDisplayTime(CurrentTime) + " / ";

                // Update
                Refresh();
            }
            #endregion

            #region DurationChanged(double seconds)
            /// <summary>
            /// This event is fired by the browser when the length of the audio is known
            /// </summary>
            [JSInvokable]
            public void DurationChanged(double seconds)
            {
                // Set the Duration
                Duration = TimeSpan.FromSeconds(seconds);
                AudioDuration = TimeHelper.FormatDisplayTime(Duration.TotalSeconds);

                // Update
                Refresh();
            }
            #endregion

            #region GraphClicked()
            /// <summary>
            /// This method is called when the Graph is Clicked
            /// </summary>
            public void GraphClicked()
            {
                // to do: Figure out the current time clicked
                // to do: Set current time in audio
            }
            #endregion

            #region OnAfterRenderAsync(bool firstRender)
            /// <summary>
            /// This event is fired after the component is displayed. The browser can't be called before this.
            /// </summary>
            protected override async Task OnAfterRenderAsync(bool firstRender)
            {
                // if this is the first time
                if (firstRender)
                {
                    // Create the reference the browser uses to send messages to this object
                    PlayerReference = DotNetObjectReference.Create(this);

                    // Connect to the browser
                    Attached = await BlazorJSBridge.Attach(JSRuntime, AudioElement, PlayerReference);
                }

                // Load the audio if needed
                await UpdateBrowser();
            }
            #endregion

            #region PlayingChanged(bool isPlaying)
            /// <summary>
            /// This event is fired by the browser when the audio is played or paused
            /// </summary>
            [JSInvokable]
            public void PlayingChanged(bool isPlaying)
            {
                // Set the value
                Playing = isPlaying;

                // Update
                Refresh();
            }
            #endregion

            #region TimeChanged(double seconds)
            /// <summary>
            /// This event is fired by the browser once per second while the audio is playing
            /// </summary>
            [JSInvokable]
            public void TimeChanged(double seconds)
            {
                // Update the time and the progressbar
                UpdateTimeLabel(TimeSpan.FromSeconds(seconds));
            }
            #endregion

        #endregion
        
        #region Methods
            
            #region DisposeAsync()
            /// <summary>
            /// This method stops the audio when this component is removed from the page
            /// </summary>
            public async ValueTask DisposeAsync()
            {
                // if connected to the browser
                if (Attached)
                {
                    // No longer connected
                    Attached = false;

                    // Disconnect
                    await BlazorJSBridge.Detach(JSRuntime, AudioElement);
                }

                // if the PlayerReference exists
                if (NullHelper.Exists(PlayerReference))
                {
                    // Dispose
                    PlayerReference.Dispose();
                }
            }
            #endregion

            #region GetBrowserUrl(string path)
            /// <summary>
            /// This method returns the url the browser needs to play a file.
            /// Paths such as C:\MySite\wwwroot\Sounds\Win.mp3 are returned as Sounds/Win.mp3.
            /// The file must be in the wwwroot folder, because the browser can't read any other files on the server.
            /// </summary>
            public static string GetBrowserUrl(string path)
            {
                // initial value
                string browserUrl = path;

                // locals
                string folderName = "wwwroot";
                int index = -1;

                // If the path string exists
                if (TextHelper.Exists(path))
                {
                    // find the wwwroot folder
                    index = path.LastIndexOf(folderName, StringComparison.OrdinalIgnoreCase);

                    // if this is a path on the server
                    if (index >= 0)
                    {
                        // Take everything after wwwroot
                        browserUrl = path.Substring(index + folderName.Length);
                        browserUrl = browserUrl.Replace("\\", "/").TrimStart('/');

                        // these have a special meaning in a url
                        browserUrl = browserUrl.Replace("%", "%25").Replace("#", "%23").Replace("?", "%3F");
                    }
                }

                // return value
                return browserUrl;
            }
            #endregion

            #region GetCurrentTime()
            /// <summary>
            /// This method returns the Current Time
            /// </summary>
            public int GetCurrentTime()
            {
                // initial value
                int currentTime = (int) CurrentTime.TotalSeconds;
                
                // return value
                return currentTime;
            }
            #endregion
            
            #region Init()
            /// <summary>
            /// This method performs initializations for this object.
            /// </summary>
            public void Init()
            {
                // Defaults
                AllowDownloads = false;
                AllowContextMenu = false;
                GraphHeight = .8;
                ProgressDisplay = "none";

                // defaulting to true
                Visible = true;

                // Start at 0
                TransitionDuration = "width 1s linear";
                PercentComplete = -1;
                
                // Default Display Time until it is set by the audio since the Duration is displayed first
                displayTime = "0:00";
                
                // Default to true
                ShowControlsContainer = true;
            }
            #endregion
            
            #region LoadAudio()
            /// <summary>
            /// This method resets the display and loads the current AudioUrl in the browser
            /// </summary>
            private void LoadAudio()
            {
                // Reset
                Playing = false;
                PlayPending = false;
                PercentComplete = 0;
                ProgressDisplay = "none";
                Duration = TimeSpan.Zero;
                AudioDuration = "";
                CurrentTime = TimeSpan.Zero;
                DisplayTime = TimeHelper.FormatDisplayTime(CurrentTime) + " / ";

                // The browser needs to load this
                LoadPending = true;
            }
            #endregion

            #region PlayOrPause()
            /// <summary>
            /// method Play Or Pause
            /// </summary>
            public void PlayOrPause()
            {
                // if there is something to play
                if (HasAudioUrl)
                {
                    // Play or pause in the browser
                    InvokeAsync(PlayOrPauseAsync);
                }
            }
            #endregion

            #region PlayOrPauseAsync()
            /// <summary>
            /// This method plays or pauses the audio in the browser
            /// </summary>
            private async Task PlayOrPauseAsync()
            {
                // if already playing
                if (Playing)
                {
                    TransitionDuration = "width 0s linear";

                    // Set this now, in case this is called again before the browser responds
                    Playing = false;

                    // Pause Playing
                    await BlazorJSBridge.Pause(JSRuntime, AudioElement);
                }
                else
                {
                    TransitionDuration = "width 1s linear";

                    // show the progressbar
                    ProgressDisplay = "block";

                    // Play as soon as the browser is ready
                    PlayPending = true;

                    // Press Play
                    await UpdateBrowser();
                }

                // Update
                Refresh();
            }
            #endregion
            
            #region ReceiveData(Message message)
            /// <summary>
            /// This method is used to receive messages from the parent page
            /// </summary>
            /// <param name="message"></param>
            public void ReceiveData(Message message)
            {
                // If the message object exists
                if (NullHelper.Exists(message))
                {
                    // If Refresh was sent
                    if (message.Text == "Refresh")
                    {
                        // hide the progressbar
                        ProgressDisplay = "none";

                        // Reset to 0
                        PercentComplete = 0;

                        // Update
                        Refresh();
                    }
                }
            }
            #endregion

            #region Refresh()
            /// <summary>
            /// method Refresh
            /// </summary>
            public void Refresh()
            {
                // Update the UI
                InvokeAsync(() =>
                {
                    StateHasChanged();
                });
            }
            #endregion

            #region SetAudioUrl(string audioFilePath)
            /// <summary>
            /// Set Audio Url
            /// </summary>
            public void SetAudioUrl(string audioFilePath)
            {
                // Set the AudioURL
                AudioUrl = audioFilePath;

                // Start at the beginning, even if this is the same file
                LoadAudio();

                // Update the UI, which also loads the audio
                Refresh();
            }
            #endregion
            
            #region SetVisible(bool visible)
            /// <summary>
            /// Sets the visibility of the AudioPlayer
            /// </summary>
            public void SetVisible(bool visible)
            {
                // Set the display
                Display = visible ? "block" : "none";
    
                // Refresh the UI
                Refresh();
            }
            #endregion
            
            #region UpdateBrowser()
            /// <summary>
            /// This method loads and plays the audio, if either is waiting
            /// </summary>
            private async Task UpdateBrowser()
            {
                // if connected to the browser
                if (Attached)
                {
                    // if there is new audio to load
                    if ((LoadPending) && (HasAudioUrl))
                    {
                        // Only load this once
                        LoadPending = false;

                        // Load
                        await BlazorJSBridge.Load(JSRuntime, AudioElement, GetBrowserUrl(AudioUrl));
                    }

                    // if waiting to play
                    if (PlayPending)
                    {
                        // Only play this once
                        PlayPending = false;

                        // Set this now, in case this is called again before the browser responds
                        Playing = true;

                        // Play, this will be false if the browser could not play this
                        Playing = await BlazorJSBridge.Play(JSRuntime, AudioElement);
                    }
                }
            }
            #endregion

            #region UpdateTimeLabel(TimeSpan currentTime)
            /// <summary>
            /// method Update Time Label
            /// </summary>
            private void UpdateTimeLabel(TimeSpan currentTime)
            {
                InvokeAsync(() =>
                {
                    CurrentTime = currentTime;

                    // Set the DisplayTime
                    DisplayTime = TimeHelper.FormatDisplayTime(CurrentTime) + " / ";

                    if (Duration.TotalSeconds > 0)
                    {
                        ProgressDisplay = "block";
                        PercentComplete = (CurrentTime.TotalSeconds / Duration.TotalSeconds) * 100;
                    }
                    else
                    {
                        ProgressDisplay = "none";
                        PercentComplete = 0;
                    }

                    // Refresh
                    Refresh();
                });
            }
            #endregion
                
        #endregion
            
        #region Properties
                
            #region AllowContextMenu
            /// <summary>
            /// This property gets or sets the value for 'AllowContextMenu'.
            /// </summary>
            [Parameter]
            public bool AllowContextMenu
            {
                get { return allowContextMenu; }
                set
                {
                    // set the value
                    allowContextMenu = value;
                        
                    // if the value for allowContextMenu is true
                    if (allowContextMenu)
                    {
                        // Erase
                        ContextMenuInfo = "return true;";
                    }
                    else
                    {
                        // This is the default value
                        ContextMenuInfo = "return false;";
                    }
                }
            }
            #endregion
                
            #region AllowDownloads
            /// <summary>
            /// This property gets or sets the value for 'AllowDownloads'.
            /// </summary>
            [Parameter]
            public bool AllowDownloads
            {
                get { return allowDownloads; }
                set
                {
                    // set the value
                    allowDownloads = value;
                        
                    // if the value for allowDownloads is true
                    if (allowDownloads)
                    {
                        // Use blank, I think this will still allow the download
                        ControlsList = "";
                    }
                    else
                    {
                        // Use blank, I think this will still allow the download
                        ControlsList = "nodownload";
                    }
                }
            }
            #endregion
                
            #region Attached
            /// <summary>
            /// This property gets or sets the value for 'Attached'.
            /// </summary>
            private bool Attached
            {
                get { return attached; }
                set { attached = value; }
            }
            #endregion
                
            #region AudioDuration
            /// <summary>
            /// This property gets or sets the value for 'AudioDuration'.
            /// </summary>
            public string AudioDuration
            {
                get { return audioDuration; }
                set { audioDuration = value; }
            }
            #endregion
                
            #region AudioElement
            /// <summary>
            /// This property gets or sets the value for 'AudioElement'.
            /// </summary>
            public ElementReference AudioElement
            {
                get { return audioElement; }
                set { audioElement = value; }
            }
            #endregion
                
            #region AudioUrl
            /// <summary>
            /// This property gets or sets the value for 'AudioUrl'.
            /// </summary>
            [Parameter]
            public string AudioUrl
            {
                get { return audioUrl; }
                set 
                {
                    // if the value changed
                    if (audioUrl != value)
                    {
                        // set the value
                        audioUrl = value;

                        // Load the new audio
                        LoadAudio();
                    }
                }
            }
            #endregion
                
            #region ContextMenuInfo
            /// <summary>
            /// This property gets or sets the value for 'ContextMenuInfo'.
            /// </summary>
            public string ContextMenuInfo
            {
                get { return contextMenuInfo; }
                set { contextMenuInfo = value; }
            }
            #endregion
                
            #region ControlsList
            /// <summary>
            /// This property gets or sets the value for 'ControlsList'.
            /// </summary>
            public string ControlsList
            {
                get { return controlsList; }
                set { controlsList = value; }
            }
            #endregion
                
            #region CurrentTime
            /// <summary>
            /// This property gets or sets the value for 'CurrentTime'.
            /// </summary>
            public TimeSpan CurrentTime
            {
                get { return currentTime; }
                set { currentTime = value; }
            }
            #endregion
            
            #region Display
            /// <summary>
            /// This property gets or sets the value for 'Display'.
            /// </summary>
            public string Display
            {
                get { return display; }
                set { display = value; }
            }
            #endregion
            
            #region DisplayTime
            /// <summary>
            /// This property gets or sets the value for 'DisplayTime'.
            /// </summary>
            public string DisplayTime
            {
                get { return displayTime; }
                set { displayTime = value; }
            }
            #endregion
                
            #region Duration
            /// <summary>
            /// This property gets or sets the value for 'Duration'.
            /// </summary>
            public TimeSpan Duration
            {
                get { return duration; }
                set { duration = value; }
            }
            #endregion
                
            #region GraphBackgroundStyle
            /// <summary>
            /// This property gets or sets the value for 'GraphBackgroundStyle'.
            /// </summary>
            public string GraphBackgroundStyle
            {
                get { return graphBackgroundStyle; }
                set { graphBackgroundStyle = value; }
            }
            #endregion
                
            #region GraphHeight
            /// <summary>
            /// This property gets or sets the value for 'GraphHeight'.
            /// </summary>
            public double GraphHeight
            {
                get { return graphHeight; }
                set
                {
                    // set the value
                    graphHeight = value;
                        
                    // set the string value
                    graphHeightStyle = graphHeight.ToString() + "vh";
                }
            }
            #endregion
                
            #region GraphHeightStyle
            /// <summary>
            /// This property gets or sets the value for 'GraphHeightStyle'.
            /// </summary>
            public string GraphHeightStyle
            {
                get { return graphHeightStyle; }
                set { graphHeightStyle = value; }
            }
            #endregion
                
            #region GraphStyle
            /// <summary>
            /// This property gets or sets the value for 'GraphStyle'.
            /// </summary>
            public string GraphStyle
            {
                get { return graphStyle; }
                set { graphStyle = value; }
            }
            #endregion
                
            #region HasAudioUrl
            /// <summary>
            /// This property returns true if the 'AudioUrl' exists.
            /// </summary>
            public bool HasAudioUrl
            {
                get
                {
                    // initial value
                    bool hasAudioUrl = (TextHelper.Exists(this.AudioUrl));
                        
                    // return value
                    return hasAudioUrl;
                }
            }
            #endregion
                
            #region HasParent
            /// <summary>
            /// This property returns true if this object has a 'Parent'.
            /// </summary>
            public bool HasParent
            {
                get
                {
                    // initial value
                    bool hasParent = (this.Parent != null);
                        
                    // return value
                    return hasParent;
                }
            }
            #endregion
                
            #region JSRuntime
            /// <summary>
            /// This property gets or sets the value for 'JSRuntime'.
            /// </summary>
            [Inject]
            public IJSRuntime JSRuntime
            {
                get { return jsRuntime; }
                set { jsRuntime = value; }
            }
            #endregion
                
            #region LoadPending
            /// <summary>
            /// This property gets or sets the value for 'LoadPending'.
            /// </summary>
            private bool LoadPending
            {
                get { return loadPending; }
                set { loadPending = value; }
            }
            #endregion
                
            #region Name
            /// <summary>
            /// This property gets or sets the value for 'Name'.
            /// </summary>
            public string Name
            {
                get { return name; }
                set { name = value; }
            }
            #endregion
                
            #region Parent
            /// <summary>
            /// This property gets or sets the value for 'Parent'.
            /// </summary>
            [Parameter]
            public IBlazorComponentParent Parent
            {
                get { return parent; }
                set
                {
                    parent = value;
                        
                    // if the value for HasParent is true
                    if (HasParent)
                    {
                        // Register with the parent
                        Parent.Register(this);
                    }
                }
            }
            #endregion
                
            #region PercentComplete
            /// <summary>
            /// This property gets or sets the value for 'PercentComplete'.
            /// </summary>
            public double PercentComplete
            {
                get { return percentComplete; }
                set { percentComplete = value; }
            }
            #endregion
            
            #region PercentCompletePercent
            /// <summary>
            /// This read only property returns the value of PercentComplete plus % sign
            /// </summary>
            public string PercentCompletePercent
            {
                
                get
                {
                    // initial value
                    string percentCompletePercent = PercentComplete + "%";                    
                    
                    // return value
                    return percentCompletePercent;
                }
            }
            #endregion
            
            #region PlayerReference
            /// <summary>
            /// This property gets or sets the value for 'PlayerReference'.
            /// </summary>
            private DotNetObjectReference<BlazorAudioPlayer> PlayerReference
            {
                get { return playerReference; }
                set { playerReference = value; }
            }
            #endregion
            
            #region Playing
            /// <summary>
            /// This property gets or sets the value for 'Playing'.
            /// </summary>
            public bool Playing
            {
                get { return playing; }
                private set { playing = value; }
            }
            #endregion
            
            #region PlayPending
            /// <summary>
            /// This property gets or sets the value for 'PlayPending'.
            /// </summary>
            private bool PlayPending
            {
                get { return playPending; }
                set { playPending = value; }
            }
            #endregion
                
            #region ProgressDisplay
            /// <summary>
            /// This property gets or sets the value for 'ProgressDisplay'.
            /// </summary>
            public string ProgressDisplay
            {
                get { return progressDisplay; }
                set { progressDisplay = value; }
            }
            #endregion
            
            #region ShowControlsContainer
            /// <summary>
            /// This property gets or sets the value for 'ShowControlsContainer'.
            /// </summary>
            [Parameter]
            public bool ShowControlsContainer
            {
                get { return showControlsContainer; }
                set { showControlsContainer = value; }
            }
            #endregion
                
            #region TransitionDuration
            /// <summary>
            /// This property gets or sets the value for 'TransitionDuration'.
            /// </summary>
            public string TransitionDuration
            {
                get { return transitionDuration; }
                set { transitionDuration = value; }
            }
            #endregion
            
            #region Visible
            /// <summary>
            /// This property gets or sets the value for 'Visible'.
            /// </summary>
            [Parameter]
            public bool Visible
            {
                get { return visible; }
                set { visible = value; }
            }
            #endregion
            
        #endregion
            
    }
    #endregion
    
}
