using Newtonsoft.Json;
using System;
using System.IO;

namespace Arcane_Acres.Utilities.Configuration
{
    /// <summary>
    /// Represents application-level configuration settings used across shared systems.
    /// </summary>
    public class AppConfig
    {
        /// <summary>
        /// Represents logging-related configuration settings.
        /// </summary>
        [JsonProperty(nameof(LoggingConfig))]
        public LoggingConfig LoggingConfig { get; set; }

        /// <summary>
        /// Represents font-related configuration settings.
        /// </summary>
        [JsonProperty(nameof(FontConfig))]
        public FontConfig FontConfig { get; set; }

        /// <summary>
        /// Represents debug-related configuration settings.
        /// </summary>
        [JsonProperty(nameof(DebugConfig))]
        public DebugConfig DebugConfig { get; set; }

        /// <summary>
        /// Creates a default application configuration used when external configuration cannot be loaded.
        /// </summary>
        /// <returns> A new instance of AppConfig with default settings.</returns>
        public static AppConfig GetDefaultAppConfig()
        {
            return new AppConfig
            {
                LoggingConfig = new LoggingConfig 
                { 
                    LoggingLevel = 1 
                },
                FontConfig = new FontConfig 
                { 
                    FontConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config", "fontConfig.json") 
                },
                DebugConfig = new DebugConfig 
                { 
                    DebugMode = false 
                }
            };
        }
    }

    /// <summary>
    /// Configuration related to logging.
    /// </summary>
    public class LoggingConfig
    {
        /// <summary>
        /// The active logging level.
        /// </summary>
        public int LoggingLevel { get; set; }
    }

    /// <summary>
    /// Configuration related to font settings.
    /// </summary>
    public class FontConfig
    {
        /// <summary>
        /// Path to the font configuration file.
        /// </summary>
        public string FontConfigPath { get; set; }
    }

    /// <summary>
    /// Configuration related to debugging features.
    /// </summary>
    public class DebugConfig
    {
        /// <summary>
        /// Indicates whether debugging mode is enabled.
        /// </summary>
        public bool DebugMode { get; set; }
    }
}
