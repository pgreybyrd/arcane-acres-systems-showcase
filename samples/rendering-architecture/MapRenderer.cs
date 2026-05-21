using Arcane_Acres.ContentManagement.Maps.Interfaces;
using Arcane_Acres.ContentManagement.Maps.LayerRenderers;
using Arcane_Acres.Utilities;
using Arcane_Acres.Utilities.Logging;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace Arcane_Acres.ContentManagement.Maps
{
    /// <summary>
    /// Coordinates map rendering by delegating individual layers to the appropriate layer renderer.
    /// </summary>
    public class MapRenderer
    {
        private Map _map;
        private ILayerRenderer _staticRenderer;
        private ILayerRenderer _dynamicRenderer;
        private Dictionary<int, Texture2D> _textureMapping;

        /// <summary>
        /// Sets the active map and initializes the renderers used for static and dynamic map layers.
        /// </summary>
        /// <param name="map">The map to render.</param>
        public void SetMap(Map map)
        {
            _map = map;
            _staticRenderer = new StaticLayerRenderer();
            _dynamicRenderer = new DynamicLayerRenderer();
            _textureMapping = new Dictionary<int, Texture2D>();
        }

        /// <summary>
        /// Renders each layer of the active map using the appropriate renderer for its render type.
        /// </summary>
        /// <param name="spriteBatch">The SpriteBatch used for drawing.</param>
        /// <param name="tileTextures">A dictionary of tile textures keyed by global tile ID.</param>
        /// <param name="graphics">The graphics device used for rendering operations.</param>
        /// <param name="camera">The active camera used for viewport transformation.</param>
        public void Render(SpriteBatch spriteBatch, Dictionary<int, Texture2D> tileTextures, GraphicsDevice graphics, Camera camera)
        {
            // TODO:
            // Move texture mapping updates into area-loading workflows
            // after dynamic region streaming is implemented. 
            _textureMapping = PrecomputeTileTextures(_map, tileTextures);

            // Delegate each map layer to the renderer responsible for its render type.
            foreach (var layer in _map.Layers)
            {
                if (layer != null)
                {
#if DEBUG
                    Logger.LogDebug("");
                    Logger.LogDebug("layer RenderType: " + layer.RenderType);
#endif
                    ILayerRenderer renderer = layer.RenderType == "static" 
                        ? _staticRenderer 
                        : _dynamicRenderer;
                    renderer.RenderLayer(spriteBatch, layer, _textureMapping, graphics, _map, camera);
                }
                else
                {
                    // Null layers indicate invalid map data and should stop rendering immediately.
                    throw new InvalidOperationException("Attempted to render a null map layer.");
                }
            }
        }

        /// <summary>
        /// Updates the cached mapping between global tile IDs and loaded tile textures.
        /// Call after loading a new map or refreshing tile texture resources.
        /// </summary>
        /// <param name="tileTextures">A dictionary of tile textures keyed by global tile ID.</param>
        public void UpdateTextureMapping(Dictionary<int, Texture2D> tileTextures)
        {
            _textureMapping = PrecomputeTileTextures(_map, tileTextures);
        }

        /// <summary>
        /// Pre-computes a mapping of global tile IDs to their respective textures. 
        /// This optimization reduces the need to look up textures during rendering.
        /// </summary>
        /// <param name="map">The tiled map containing the tilesets.</param>
        /// <param name="tileTextures">A dictionary mapping texture IDs to Texture2D objects.</param>
        /// <returns>A dictionary mapping global tile IDs to textures.</returns>
        private static Dictionary<int, Texture2D> PrecomputeTileTextures(Map map, Dictionary<int, Texture2D> tileTextures)
        {
            var textureMapping = new Dictionary<int, Texture2D>();

            foreach (var tileset in map.Tilesets)
            {
                for (int id = tileset.GlobalId; id < tileset.GlobalId + tileset.TileCount; id++)
                {
                    if (tileTextures.TryGetValue(id, out Texture2D texture))
                    {
                        textureMapping[id] = texture;
                    }
                }
            }

            return textureMapping;
        }
    }
}