// AppConfig.cs

using Newtonsoft.Json;

namespace Arcane_Acres.Utilities.Configuration
{
    /// <summary>
    /// Represents the application configuration settings, aligning with the structure of the configuration JSON file.
    /// </summary>
    /// <remarks>
    /// Designed for use with <see cref="ConfigManager"/> to support
    /// centralized loading, validation, and fallback configuration behavior.
    /// </remarks>
    public class GameConfig
    {
        /// <summary>
        /// Graphics settings for the game.
        /// </summary>
        [JsonProperty(nameof(GraphicsSettings))]
        public GraphicsSettings GraphicsSettings { get; set; }

        /// <summary>
        /// Audio settings for the game.
        /// </summary>
        [JsonProperty(nameof(AudioSettings))]
        public AudioSettings AudioSettings { get; set; }

        /// <summary>
        /// Gameplay preferences and settings.
        /// </summary>
        [JsonProperty(nameof(GameplayPreferences))]
        public GameplayPreferences GameplayPreferences { get; set; }

        /// <summary>
        /// User interface settings.
        /// </summary>
        [JsonProperty(nameof(UISettings))]
        public UISettings UISettings { get; set; }

        /// <summary>
        /// Network settings, relevant if the game has online features.
        /// </summary>
        [JsonProperty(nameof(NetworkSettings))]
        public NetworkSettings NetworkSettings { get; set; }

        /// <summary>
        /// Accessibility options for the game.
        /// </summary>
        [JsonProperty(nameof(AccessibilityOptions))]
        public AccessibilityOptions AccessibilityOptions { get; set; }

        /// <summary>
        /// Performance tweaks and settings.
        /// </summary>
        [JsonProperty(nameof(PerformanceTweaks))]
        public PerformanceTweaks PerformanceTweaks { get; set; }

        /// <summary>
        /// Miscellaneous game settings.
        /// </summary>
        [JsonProperty(nameof(MiscellaneousSettings))]
        public MiscellaneousSettings MiscellaneousSettings { get; set; }

        /// <summary>
        /// Default settings for player customization.
        /// </summary>
        [JsonProperty(nameof(PlayerCustomizationDefaults))]
        public PlayerCustomizationDefaults PlayerCustomizationDefaults { get; set; }

        // Private constructor to prevent direct instantiation
        private GameConfig() { }

        /// <summary>
        /// Sets default settings in case of error loading or reading config.json file (from LoadConfig).
        /// </summary>
        /// <returns></returns>
        public static GameConfig GetDefaultGameConfig()
        {
            return new GameConfig
            {
                GraphicsSettings = new GraphicsSettings 
                { 
                    ScreenResolution = "1920x1080", 
                    FullScreenMode = true, 
                    VSync = true, 
                    ScreenWidth = 800, 
                    ScreenHeight = 400, 
                    TileSize = 16, 
                    ScaleValue = 1 
                },
                AudioSettings = new AudioSettings 
                { 
                    MasterVolume = 100, 
                    MusicVolume = 80, 
                    SoundEffectsVolume = 80, 
                    AmbientSoundsVolume = 70 
                },
                GameplayPreferences = new GameplayPreferences 
                {
                    DifficultyLevel = "Normal", 
                    CameraSensitivity = 1.0f, 
                    CameraInversion = false 
                },
                UISettings = new UISettings 
                { 
                    UIScale = 2, 
                    UITransparency = 0.8f, 
                    ColorblindMode = false, 
                    Language = "English", 
                    Font = "Default" 
                },
                NetworkSettings = new NetworkSettings 
                { 
                    ServerConnectivity = "Online", 
                    ChatFilter = true 
                },
                AccessibilityOptions = new AccessibilityOptions 
                { 
                    Subtitles = true, 
                    TextSize = "Medium", 
                    HighContrastMode = false 
                },
                PerformanceTweaks = new PerformanceTweaks 
                { 
                    FrameRateCap = 60,
                    ParticleEffectsDetail = "High" 
                },
                MiscellaneousSettings = new MiscellaneousSettings 
                { 
                    DataUsagePreferences = "Optimized" 
                },
                PlayerCustomizationDefaults = new PlayerCustomizationDefaults 
                { 
                    /* Populate as needed */ 
                },
            };
        }
    }

    /// <summary>
    /// Graphics settings for the game. Can be modified by player in settings menu.
    /// </summary>
    public class GraphicsSettings
    {
        /// <summary>
        /// Preferred screen resolution for the game.
        /// </summary>
        [JsonProperty(nameof(ScreenResolution))]
        public string ScreenResolution { get; set; }

        /// <summary>
        /// Indicates whether the game should run in fullscreen mode.
        /// </summary>
        [JsonProperty(nameof(FullScreenMode))]
        public bool FullScreenMode { get; set; }

        /// <summary>
        /// Indicates whether V-Sync is enabled.
        /// </summary>
        [JsonProperty(nameof(VSync))]
        public bool VSync { get; set; }

        /// <summary>
        /// Full screen size width in pixels.
        /// </summary>
        [JsonProperty(nameof(ScreenWidth))]
        public int ScreenWidth { get; set; }

        /// <summary>
        /// Full screen size height in pixels.
        /// </summary>
        [JsonProperty(nameof(ScreenHeight))]
        public int ScreenHeight { get; set; }

        /// <summary>
        /// Original base tile size in all artwork.
        /// </summary>
        [JsonProperty(nameof(TileSize))]
        public int TileSize { get; set; }

        /// <summary>
        /// General scale value used in the application.
        /// </summary>
        [JsonProperty(nameof(ScaleValue))]
        public int ScaleValue { get; set; }
    }

    /// <summary>
    /// Audio settings for the game. Can be modified by player in settings menu.
    /// </summary>
    public class AudioSettings
    {
        /// <summary>
        /// Master volume level for the game.
        /// </summary>
        [JsonProperty(nameof(MasterVolume))]
        public int MasterVolume { get; set; }

        /// <summary>
        /// Music volume level.
        /// </summary>
        [JsonProperty(nameof(MusicVolume))]
        public int MusicVolume { get; set; }

        /// <summary>
        /// Volume level for sound effects.
        /// </summary>
        [JsonProperty(nameof(SoundEffectsVolume))]
        public int SoundEffectsVolume { get; set; }

        /// <summary>
        /// Volume level for ambient sounds.
        /// </summary>
        [JsonProperty(nameof(AmbientSoundsVolume))]
        public int AmbientSoundsVolume { get; set; }
    }

    /// <summary>
    /// Gameplay preferences for the game, like difficulty, camera settings, auto-save. Can be modified by player in settings menu.
    /// </summary>
    public class GameplayPreferences
    {
        /// <summary>
        /// Difficulty level of the game.
        /// </summary>
        [JsonProperty(nameof(DifficultyLevel))]
        public string DifficultyLevel { get; set; }

        /// <summary>
        /// Sensitivity of the camera control.
        /// </summary>
        [JsonProperty(nameof(CameraSensitivity))]
        public float CameraSensitivity { get; set; }

        /// <summary>
        /// Indicates whether camera controls are inverted.
        /// </summary>
        [JsonProperty(nameof(CameraInversion))]
        public bool CameraInversion { get; set; }

        /// <summary>
        /// Interval for auto-saving the game progress.
        /// </summary>
        [JsonProperty(nameof(AutoSaveInterval))]
        public int AutoSaveInterval { get; set; }
    }

    /// <summary>
    /// User Interface settings for the game. Can be modified by player in settings menu.
    /// </summary>
    public class UISettings
    {
        /// <summary>
        /// Scale factor for the user interface.
        /// </summary>
        [JsonProperty(nameof(UIScale))]
        public int UIScale { get; set; }

        /// <summary>
        /// Transparency level of the user interface.
        /// </summary>
        [JsonProperty(nameof(UITransparency))]
        public float UITransparency { get; set; }

        /// <summary>
        /// Indicates whether colorblind mode is enabled.
        /// </summary>
        [JsonProperty(nameof(ColorblindMode))]
        public bool ColorblindMode { get; set; }

        /// <summary>
        /// Language setting for the game's user interface.
        /// </summary>
        [JsonProperty(nameof(Language))]
        public string Language { get; set; }

        /// <summary>
        /// Font setting for the game's user interface.
        /// </summary>
        [JsonProperty(nameof(Font))]
        public string Font { get; set; }
    }

    /// <summary>
    /// Network settings for the game when/if multi-player is implemented. Can be modified by player in settings menu.
    /// </summary>
    public class NetworkSettings
    {
        /// <summary>
        /// Settings related to server connectivity.
        /// </summary>
        [JsonProperty(nameof(ServerConnectivity))]
        public string ServerConnectivity { get; set; }

        /// <summary>
        /// Indicates whether a chat filter is active.
        /// </summary>
        [JsonProperty(nameof(ChatFilter))]
        public bool ChatFilter { get; set; }
    }

    /// <summary>
    /// Accessibility options for the game. Can be modified by player in settings menu.
    /// </summary>
    public class AccessibilityOptions
    {
        /// <summary>
        /// Indicates whether subtitles are enabled.
        /// </summary>
        [JsonProperty(nameof(Subtitles))]
        public bool Subtitles { get; set; }

        /// <summary>
        /// Text size setting for better readability.
        /// </summary>
        [JsonProperty(nameof(TextSize))]
        public string TextSize { get; set; }

        /// <summary>
        /// Indicates whether high contrast mode is enabled.
        /// </summary>
        [JsonProperty(nameof(HighContrastMode))]
        public bool HighContrastMode { get; set; }
    }

    /// <summary>
    /// Performance options for the game. Can be modified by player in settings menu.
    /// </summary>
    public class PerformanceTweaks
    {
        /// <summary>
        /// Frame rate cap for the game.
        /// </summary>
        [JsonProperty(nameof(FrameRateCap))]
        public int FrameRateCap { get; set; }

        /// <summary>
        /// Detail level for particle effects.
        /// </summary>
        [JsonProperty(nameof(ParticleEffectsDetail))]
        public string ParticleEffectsDetail { get; set; }
    }

    /// <summary>
    /// Miscellaneous settings for the game. Can be modified by player in settings menu.
    /// </summary>
    public class MiscellaneousSettings
    {
        /// <summary>
        /// Preferences for data usage.
        /// </summary>
        [JsonProperty(nameof(DataUsagePreferences))]
        public string DataUsagePreferences { get; set; }
    }

    /// <summary>
    /// Player customization defaults for the game, like appearance and plot customizations. Can be modified by player in settings menu.
    /// </summary>
    public class PlayerCustomizationDefaults
    {
        // TODO: Implement PlayerCustomizationDefaults
    }
}
