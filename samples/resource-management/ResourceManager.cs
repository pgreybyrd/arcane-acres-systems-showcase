using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Arcane_Acres.Utilities.Logging;
using System.Collections.Generic;
using System;

namespace Arcane_Acres.ContentManagement
{
    /// <summary>
    /// Manages the loading, caching, and unloading of textures to optimize resource usage.
    /// </summary>
    public class ResourceManager : IResourceManager
    {
        private readonly ContentManager _contentManager;
        private readonly Dictionary<string, Texture2D> _textureCache = new();
        private bool _isDisposed;

        /// <summary>
        /// Initializes a new instance of the ResourceManager class.
        /// </summary>
        /// <param name="contentManager">The content manager to load resources from.</param>
        public ResourceManager(ContentManager contentManager)
        {
            _contentManager = contentManager ?? throw new ArgumentNullException(nameof(contentManager), "ContentManager cannot be null.");
#if DEBUG
            Logger.LogDebug("ResourceManager instantiated.");
#endif
        }

        /// <summary>
        /// Loads a texture from cache if available; otherwise loads it from disk.
        /// </summary>
        /// <param name="path">The file path of the texture to load.</param>
        /// <returns>The Texture2D object of the loaded texture.</returns>
        public Texture2D LoadTexture(string path)
        {
#if DEBUG
            Logger.LogDebug($"Attempting to load texture: {path}");
#endif
            if (!_textureCache.TryGetValue(path, out Texture2D texture))
            {
#if DEBUG
                Logger.LogDebug($"Texture not found in cache, loading from disk: {path}");
#endif
                try
                {
                    texture = _contentManager.Load<Texture2D>(path);
                    _textureCache[path] = texture;
#if DEBUG
                    Logger.LogDebug($"Cached texture: {path}");
#endif
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, $"Failed to load texture {path}.");
                    throw;
                }
            }
            else
            {
#if DEBUG
                Logger.LogDebug($"Returning cached texture for {path}.");
#endif
            }

            return texture;
        }

        /// <summary>
        /// Unloads and disposes of a texture identified by its file path.
        /// </summary>
        /// <param name="path">The file path of the texture to unload.</param>
        public void UnloadTexture(string path)
        {
#if DEBUG
            Logger.LogDebug($"Attempting to unload texture: {path}");
#endif
            if (_textureCache.TryGetValue(path, out Texture2D texture))
            {
                texture.Dispose();
                _textureCache.Remove(path);
#if DEBUG
                Logger.LogDebug($"Texture disposed and removed from cache: {path}");
#endif
            }
            else
            {
#if DEBUG
                Logger.LogDebug($"Texture not found in cache, cannot unload: {path}");
#endif
            }
        }

        /// <summary>
        /// Disposes all managed resources.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Disposes of the resources held by this instance.
        /// </summary>
        /// <param name="disposing">Indicates whether the method is being called from the Dispose method (true) or from a finalizer (false).</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_isDisposed && disposing)
            {
                // Dispose all managed resources (textures in this case).
                foreach (var texture in _textureCache.Values)
                    texture.Dispose();
                _textureCache.Clear();
                _contentManager.Dispose();
                _isDisposed = true;
#if DEBUG
                Logger.LogDebug("ResourceManager disposed all textures.");
#endif
            }
        }

        /// <summary>
        /// Destructor to clean up unmanaged resources.
        /// </summary>
        ~ResourceManager()
        {
            Dispose(false);
        }
    }
}
