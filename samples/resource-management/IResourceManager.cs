using Microsoft.Xna.Framework.Graphics;
using System;

namespace Arcane_Acres.ContentManagement
{
    /// <summary>
    /// Manages the loading, caching, and unloading of textures to optimize resource usage.
    /// </summary>
    public interface IResourceManager : IDisposable
    {
        /// <summary>
        /// Loads a texture from cache if available; otherwise loads it from disk.
        /// </summary>
        /// <param name="path">The file path of the texture to load.</param>
        /// <returns>The Texture2D object of the loaded texture.</returns>
        Texture2D LoadTexture(string path);

        /// <summary>
        /// Unloads and disposes of a texture identified by its file path.
        /// </summary>
        /// <param name="path">The file path of the texture to unload.</param>
        void UnloadTexture(string path);
    }
}
