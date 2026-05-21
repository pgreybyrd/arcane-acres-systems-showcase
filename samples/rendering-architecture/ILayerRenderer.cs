using Arcane_Acres.Utilities;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Arcane_Acres.ContentManagement.Maps.Interfaces
{
    /// <summary>
    /// Defines the contract for rendering map layers within the game's rendering pipeline.
    /// </summary>
    public interface ILayerRenderer
    {
        /// <summary>
        /// Renders a map layer using the provided rendering context and texture mappings.
        /// </summary>
        /// <param name="spriteBatch">The SpriteBatch used for drawing textures.</param>
        /// <param name="layer">The map layer being rendered.</param>
        /// <param name="textureMapping">Maps tile identifiers to their associated textures.</param>
        /// <param name="graphics">The graphics device used for rendering operations.</param>
        /// <param name="map">The active map containing layer and tile data.</param>
        /// <param name="camera">The camera used to determine the current viewport.</param>
        void RenderLayer(
            SpriteBatch spriteBatch, 
            TiledMapLayer layer, 
            Dictionary<int, 
            Texture2D> textureMapping, 
            GraphicsDevice graphics, 
            Map map, 
            Camera camera);
    }
}
