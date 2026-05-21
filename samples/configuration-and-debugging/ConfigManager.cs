using Arcane_Acres.Utilities.Logging;
using Newtonsoft.Json;
using System;
using System.IO;

namespace Arcane_Acres.Utilities.Configuration
{
    /// <summary>
    /// Manages the loading, saving, and provision of application configuration settings.
    /// </summary>
    public static class ConfigManager
    {
        /// <summary>
        /// Attempts to load the game configuration from a predefined location.
        /// If loading fails, defaults to a set of predefined configuration settings.
        /// </summary>
        /// <returns>
        /// The loaded <see cref="GameConfig"/> instance if successful;
        /// otherwise, a default <see cref="GameConfig"/> instance.
        /// </returns>
        /// <remarks>
        /// This method encapsulates the logic for handling any exceptions that occur 
        /// during the loading of the configuration file. It ensures that the application
        /// can always access a valid set of configuration settings, either from the 
        /// configuration file or from a set of hard-coded defaults, thus enhancing 
        /// the robustness and reliability of configuration management.
        /// </remarks>
        public static GameConfig GetGameConfig()
        {
            try
            {
                return LoadGameConfig();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to load GameConfig. Using defaults.");
                return GameConfig.GetDefaultGameConfig();
            }
        }

        /// <summary>
        /// Retrieves the application configuration, loading from file or using defaults if necessary.
        /// </summary>
        /// <returns>The application configuration settings.</returns>
        /// <exception cref="Exception">Thrown if an unexpected error occurs during the loading process.</exception>
        public static AppConfig GetAppConfig()
        {
            try
            {
                return LoadAppConfig();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to load AppConfig. Using defaults.");
                return AppConfig.GetDefaultAppConfig();
            }
        }

        /// <summary>
        /// Loads the game configuration from a JSON file.
        /// </summary>
        /// <returns>An initialized GameConfig object.</returns>
        /// <exception cref="FileNotFoundException">Thrown when the configuration file cannot be found.</exception>
        /// <exception cref="IOException">Thrown when an IO error occurs while reading the configuration file.</exception>
        /// <exception cref="JsonSerializationException">Thrown when parsing the configuration file fails.</exception>
        /// <exception cref="InvalidOperationException">Thrown when deserialization of the config file returns null.</exception>
        public static GameConfig LoadGameConfig()
        {
            try
            {
                string gameConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config", "gameConfig.json");
                var gameConfigJson = File.ReadAllText(gameConfigPath);
                var gameConfig = JsonConvert.DeserializeObject<GameConfig>(gameConfigJson);

                if (gameConfig == null)
                {
#if DEBUG
                    Logger.LogDebug("Error: failed to deserialize config.json in ConfigManager.cs.");
#endif
                    throw new InvalidOperationException("Failed to deserialize the GameConfig.");
                }

                return gameConfig;
            }
            catch (FileNotFoundException ex)
            {
#if DEBUG
                Logger.LogDebug("Game configuration file not found in ConfigManager.cs.");
#endif
                Logger.LogError(ex, "Error in ConfigManager.cs: Game configuration file not found.");
                throw;
            }
            catch (IOException ex)
            {
#if DEBUG
                Logger.LogDebug("An IO error occurred while reading the configuration file in ConfigManager.cs.");
#endif
                Logger.LogError(ex, "Error in ConfigManager.cs: An IO error occurred while reading the game configuration file.");
                throw;
            }
            catch (JsonSerializationException ex)
            {
#if DEBUG
                Logger.LogDebug("An error occurred while parsing the game configuration file in ConfigManager.cs.");
#endif
                Logger.LogError(ex, "Error in ConfigManager.cs: An error occurred while parsing the game configuration file.");
                throw;
            }
            catch (Exception ex)
            {
#if DEBUG
                Logger.LogDebug($"An unexpected error occurred in ConfigManager.cs: {ex.Message}");
#endif
                Logger.LogError(ex, "Error in ConfigManager.cs: An unexpected error occurred.");
                throw;
            }
        }

        /// <summary>
        /// Loads the application configuration from a JSON file.
        /// </summary>
        /// <returns>An initialized AppConfig object.</returns>
        /// <exception cref="FileNotFoundException">Thrown when the configuration file cannot be found.</exception>
        /// <exception cref="IOException">Thrown when an IO error occurs while reading the configuration file.</exception>
        /// <exception cref="JsonSerializationException">Thrown when parsing the configuration file fails.</exception>
        /// <exception cref="InvalidOperationException">Thrown when deserialization of the config file returns null.</exception>
        public static AppConfig LoadAppConfig()
        {
            try
            {
                string appConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config", "appConfig.json");
                var appConfigJson = File.ReadAllText(appConfigPath);
                var appConfig = JsonConvert.DeserializeObject<AppConfig>(appConfigJson);

                if (appConfig == null)
                {
#if DEBUG
                    Logger.LogDebug("Error: failed to deserialize config.json in ConfigManager.cs.");
#endif
                    throw new InvalidOperationException("Failed to deserialize the AppConfig.");
                }

                return appConfig;
            }
            catch (FileNotFoundException ex)
            {
#if DEBUG
                Logger.LogDebug("App configuration file not found in ConfigManager.cs.");
#endif
                Logger.LogError(ex, "Error in ConfigManager.cs: App configuration file not found.");
                throw;
            }
            catch (IOException ex)
            {
#if DEBUG
                Logger.LogDebug("An IO error occurred while reading the app configuration file in ConfigManager.cs.");
#endif
                Logger.LogError(ex, "Error in ConfigManager.cs: An IO error occurred while reading the app configuration file.");
                throw;
            }
            catch (JsonSerializationException ex)
            {
#if DEBUG
                Logger.LogDebug("An error occurred while parsing the app configuration file in ConfigManager.cs.");
#endif
                Logger.LogError(ex, "Error in ConfigManager.cs: An error occurred while parsing the app configuration file.");
                throw;
            }
            catch (Exception ex)
            {
#if DEBUG
                Logger.LogDebug($"An unexpected error occurred in ConfigManager.cs: {ex.Message}");
#endif
                Logger.LogError(ex, "Error in ConfigManager.cs: An unexpected error occurred.");
                throw;
            }
        }

        /// <summary>
        /// Saves the specified game configuration to a file at the provided file path.
        /// </summary>
        /// <param name="gameConfig">The game configuration to save.</param>
        /// <param name="filePath">The file path to save the configuration to.</param>
        /// <exception cref="Exception">Thrown if an error occurs during the file writing process.</exception>
        public static void SaveGameConfig(GameConfig gameConfig, string filePath)
        {
            string jsonString = JsonConvert.SerializeObject(gameConfig, Formatting.Indented);

            try
            {
                File.WriteAllText(filePath, jsonString);
#if DEBUG
                Logger.LogDebug("Game configuration saved successfully.");
#endif
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to save game configuration.");
            }
        }

    }
}

