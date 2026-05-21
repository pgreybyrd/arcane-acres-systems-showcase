using Arcane_Acres.ContentManagement.Maps.Interfaces;
using Arcane_Acres.Utilities.Configuration;
using Arcane_Acres.Utilities.Logging;
using Arcane_Acres.Utilities;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using System.IO;

namespace Arcane_Acres.ContentManagement.Maps.LayerRenderers
{
    /// <summary>
    /// Responsible for rendering static layers within the game. Static layers typically include background,
    /// terrain, and any non-moving elements within a game map.
    /// </summary>
    public class StaticLayerRenderer : ILayerRenderer
    {
        /// <summary>
        /// Holds configuration settings for the game, including preferences for rendering and gameplay.
        /// </summary>
        private readonly GameConfig _gameConfig;

        /// <summary>
        /// A scaling factor applied to the rendering of tiles, allowing for dynamic resizing of content.
        /// based on game settings or display resolution.
        /// </summary>
        private readonly int _scale;

        /// <summary>
        /// Initializes a new instance of the StaticLayerRenderer class and prepares configuration values used for rendering static map layers.
        /// </summary>
        public StaticLayerRenderer()
        {
            try
            {
                _gameConfig = ConfigManager.GetGameConfig();

                _scale = _gameConfig.GraphicsSettings.ScaleValue;

#if DEBUG
                Logger.LogDebug($"StaticLayerRenderer initialized with scale: {_scale}.");
#endif
            }
            catch (Exception ex)
            {
                // Log an error if there's an issue fetching the configuration or initializing the renderer
                Logger.LogError(ex, "Error initializing StaticLayerRenderer. Check the configuration and parameters.");

                // Depending on your error handling strategy, consider re-throwing the exception, handling it gracefully, or initializing with default values
            }
        }


        /// <summary>
        /// Renders a specific layer of the map, utilizing caching for static layers to improve rendering performance.
        /// This method checks if a rendered version of the static layer already exists in the cache. If so, it uses the cached
        /// version to avoid re-rendering the unchanged layer, enhancing efficiency. If not, it renders the layer to a new cache.
        /// </summary>
        /// <param name="spriteBatch">The SpriteBatch instance used for drawing textures on the screen.</param>
        /// <param name="layer">The layer to be rendered, which could be static or dynamic in nature.</param>
        /// <param name="textureMapping">A mapping from global tile IDs to their respective textures, facilitating quick access during rendering.</param>
        /// <param name="graphics">The GraphicsDevice instance used for managing rendering states and resources.</param>
        /// <param name="map">The current map being rendered, containing all relevant layer and tile information.</param>
        /// <param name="camera">The camera object representing the current viewport and view matrix, used for determining what part of the layer to render.</param>
        public void RenderLayer(SpriteBatch spriteBatch, TiledMapLayer layer, Dictionary<int, Texture2D> textureMapping, GraphicsDevice graphics, Map map, Camera camera)
        {
#if DEBUG
            Logger.LogDebug($"Attempting to render layer: {layer?.Name ?? "Unknown"}.");
#endif

            if (layer != null)
            {
                // Check if the layer has a cached version; if not, render it to cache first
                if (layer.Cache == null)
                {
#if DEBUG
                    Logger.LogDebug("Cache for layer does not exist. Rendering layer to cache.");
#endif
                    RenderLayerToCache(spriteBatch, layer, graphics, map, textureMapping);
                }

                // Draw the layer from cache
                DrawCachedLayer(spriteBatch, layer, camera);
            }
            else
            {
                // Log error or handle null layer case appropriately
#if DEBUG
                Logger.LogDebug("Attempted to render a null layer. Skipping rendering.");
#endif
                // Future improvement: fallback rendering or placeholder handling could be added here.
            }
        }

        /// <summary>
        /// Renders a specified layer to a cache to improve rendering performance. This method is particularly useful for static layers
        /// that do not change frequently, allowing their rendered state to be stored and reused without re-rendering every frame.
        /// </summary>
        /// <param name="spriteBatch">The SpriteBatch used for drawing textures.</param>
        /// <param name="layer">The layer to be rendered and cached.</param>
        /// <param name="graphics">The GraphicsDevice for handling rendering operations.</param>
        /// <param name="map">The current map containing the layer being rendered.</param>
        /// <param name="textureMapping">A dictionary mapping global tile IDs to their respective textures.</param>
        private void RenderLayerToCache(SpriteBatch spriteBatch, TiledMapLayer layer, GraphicsDevice graphics, Map map, Dictionary<int, Texture2D> textureMapping)
        {
#if DEBUG
            Logger.LogDebug($"Beginning to render layer '{layer.Name}' to cache for performance optimization.");
#endif

            // Calculate the dimensions required for the cache based on the layer size and scale
            int requiredWidth = layer.Width * map.TileWidth * _scale;
            int requiredHeight = layer.Height * map.TileHeight * _scale;

            // Validate or recreate the cache if dimensions mismatch
            if (layer.Cache != null && (layer.Cache.Width != requiredWidth || layer.Cache.Height != requiredHeight))
            {
#if DEBUG
                Logger.LogDebug("Cache dimensions mismatch. Recreating cache.");
#endif
                layer.Cache.Dispose();
                layer.Cache = null; // Clear reference to allow GC
            }

            if (layer.Cache == null)
            {
                layer.Cache = new RenderTarget2D(graphics, requiredWidth, requiredHeight);
                graphics.SetRenderTarget(layer.Cache); // Set the render target to the layer's cache
                graphics.Clear(Color.Transparent); // Clear with transparency to maintain layer transparency
            }

            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null);

            // Iterate through each tile in the layer
            for (int y = 0; y < layer.Height; y++)
            {
                for (int x = 0; x < layer.Width; x++)
                {
                    int index = y * layer.Width + x;
                    int globalTileId = layer.Data[index];

                    if (globalTileId == -1) continue; // Skip empty tiles

                    if (textureMapping.TryGetValue(globalTileId, out Texture2D texture))
                    {
                        Vector2 position = new(x * map.TileWidth * _scale, y * map.TileHeight * _scale);
                        spriteBatch.Draw(
                            texture, 
                            position, 
                            null, 
                            Color.White, 
                            0f, 
                            Vector2.Zero, 
                            _scale, 
                            SpriteEffects.None, 
                            0f);
                    }
                    else
                    {
                        // Log missing texture scenario
#if DEBUG
                        Logger.LogDebug($"Missing texture for GlobalId: {globalTileId}. Using placeholder texture.");
#endif
                        // Consider using a placeholder texture here to avoid rendering issues
                    }
                }
            }

            spriteBatch.End(); // Ensure spriteBatch is ended before changing render targets
            graphics.SetRenderTarget(null); // Reset render target to the main screen

#if DEBUG
            // Save the rendered cache to a file for debugging purposes (optional)
            string debugFilePath = Path.Combine(Environment.CurrentDirectory, "DebugCache.png");
            using (var stream = File.Create(debugFilePath))
            {
                layer.Cache.SaveAsPng(stream, layer.Cache.Width, layer.Cache.Height);
            }
            Logger.LogDebug("Layer cache rendered and saved for debugging.");
#endif
        }

        /// <summary>
        /// Draws a previously cached layer onto the screen, applying transformations based on the camera's current position and zoom.
        /// This method optimizes rendering by drawing from a cache instead of individually rendering each tile.
        /// </summary>
        /// <param name="spriteBatch">The SpriteBatch used for drawing textures on the screen.</param>
        /// <param name="layer">The layer to be drawn, which should have its content cached in a RenderTarget2D.</param>
        /// <param name="camera">The camera object, which provides the necessary transformations based on the player's view.</param>
        private static void DrawCachedLayer(SpriteBatch spriteBatch, TiledMapLayer layer, Camera camera)
        {
#if DEBUG
            //Logger.LogDebug($"Attempting to draw cached layer '{layer.Name}' using the camera's transform.");
#endif

            if (layer.Cache != null) // Ensure the cache exists before attempting to draw
            {
                // Begin drawing using the camera's transform matrix for proper scaling and positioning
                spriteBatch.Begin(
                    SpriteSortMode.Deferred, 
                    BlendState.AlphaBlend, 
                    SamplerState.PointClamp, 
                    null, 
                    null, 
                    null, 
                    camera.Transform);

                // Draw the entire cached layer at once, significantly improving performance
                spriteBatch.Draw(
                    layer.Cache, 
                    Vector2.Zero, 
                    null, 
                    Color.White, 
                    0f, 
                    Vector2.Zero, 
                    1f, 
                    SpriteEffects.None, 
                    0f);

                spriteBatch.End(); // End the sprite batch to apply the drawing to the screen

#if DEBUG
                //Logger.LogDebug($"Successfully drew cached layer '{layer.Name}' to screen.");
#endif
            }
            else
            {
                // Log an error if the layer's cache is unexpectedly null
                Logger.LogError(
                    new Exception($"Cache is null for layer '{layer.Name}'."), "Attempted to draw a layer without a cache. This should not happen and indicates a logic error in the caching process.");

                // Implement error handling strategy here, e.g., fallback to a slower rendering method or show a placeholder/error graphic
            }
        }
    }
}
