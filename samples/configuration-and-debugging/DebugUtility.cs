using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Arcane_Acres.Utilities.Debug
{
    /// <summary>
    /// Provides reusable rendering helpers for visual debugging and development tooling.
    /// </summary>
    public static class DebugUtility
    {
        /// <summary>
        /// Draws a debug rectangle used for visualizing boundaries and collision areas.
        /// </summary>
        /// <param name="spriteBatch"> The SpriteBatch used for drawing.</param>
        /// <param name="graphicsDevice">Graphics device used for creating textures.</param>
        /// <param name="rectangle">Rectangle to draw.</param>
        /// <param name="color">Color of lines of rectangle.</param>
        /// <param name="scale">Scale of line thickness for drawing.</param>
        public static void DrawDebugRectangle(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice, Rectangle rectangle, Color color, int scale)
        {
            Texture2D pixel = new(graphicsDevice, 1, 1, false, SurfaceFormat.Color);
            pixel.SetData(new[] { Color.White }); // A single white pixel

            // Adjust line thickness according to the scale
            int lineThickness = scale; // This line adjusts the thickness based on the scale

            // Draw top line
            spriteBatch.Draw(
                pixel,
                new Rectangle(rectangle.Left, rectangle.Top, rectangle.Width, lineThickness),
                color);
            // Draw bottom line
            spriteBatch.Draw(
                pixel,
                new Rectangle(rectangle.Left, rectangle.Bottom, rectangle.Width, lineThickness),
                color);
            // Draw left line
            spriteBatch.Draw(
                pixel,
                new Rectangle(rectangle.Left, rectangle.Top, lineThickness, rectangle.Height),
                color);
            // Draw right line
            spriteBatch.Draw(
                pixel,
                new Rectangle(rectangle.Right, rectangle.Top, lineThickness, rectangle.Height),
                color);

            pixel.Dispose(); // Dispose of the texture after drawing
        }

        /// <summary>
        /// Draws a crosshair at the specified world position for debugging purposes.
        /// </summary>
        /// <param name="spriteBatch">The sprite batch used for drawing.</param>
        /// <param name="graphicsDevice">The graphics device for creating textures.</param>
        /// <param name="position">The position to draw the crosshair at.</param>
        /// <param name="size">The size of the crosshair.</param>
        /// <param name="color">The color of the crosshair.</param>
        /// <param name="scale">The line thickness used when drawing the crosshair.</param>
        public static void DrawDebugCrosshair(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice, Vector2 position, int size, Color color, int scale)
        {
#if DEBUG
            Logger.LogDebug($"Crosshair center: {position}");
#endif
            Texture2D pixel = new(graphicsDevice, 1, 1, false, SurfaceFormat.Color);
            pixel.SetData(new[] { Color.White }); // A single white pixel

            int halfSize = size / 2;

            // Horizontal line
            spriteBatch.Draw(
                pixel, 
                new Rectangle((int)position.X - halfSize, (int)position.Y, size, scale), 
                color);
            // Vertical line
            spriteBatch.Draw(
                pixel, 
                new Rectangle((int)position.X, (int)position.Y - halfSize, scale, size), 
                color);

            pixel.Dispose(); // Dispose of the texture after drawing
        }
    }
}
