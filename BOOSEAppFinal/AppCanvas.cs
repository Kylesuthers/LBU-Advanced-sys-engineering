using System.Drawing;
using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Provides a drawing canvas implementation for the BOOSE application, supporting basic drawing operations such as lines, shapes, and text.
    /// </summary>
    public class AppCanvas : ICanvas
    {
        /// <summary>
        /// Gets the current active <see cref="AppCanvas"/> instance, or null if none is set.
        /// </summary>
        /// <summary>
        /// Gets the current active <see cref="AppCanvas"/> instance, or null if none is set.
        /// </summary>
        public static AppCanvas? Current { get; private set; }

        private Bitmap bitmap = null!;
        private Graphics graphics = null!;

        // Shared pen + brush (re-created whenever colour changes)
        private Pen currentPen = null!;
        private SolidBrush currentBrush = null!;

        /// <summary>
        /// Gets or sets the current X position of the drawing cursor.
        /// </summary>
        public int Xpos { get; set; }

        /// <summary>
        /// Gets or sets the current Y position of the drawing cursor.
        /// </summary>
        public int Ypos { get; set; }

        /// <summary>
        /// Gets or sets the current pen color used for drawing.
        /// </summary>
        public object PenColour { get; set; } = Color.Black;

        /// <summary>
        /// Gets the width of the canvas.
        /// </summary>
        public int Width => bitmap.Width;

        /// <summary>
        /// Gets the height of the canvas.
        /// </summary>
        public int Height => bitmap.Height;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppCanvas"/> class with the specified width and height.
        /// </summary>
        /// <param name="width">The width of the canvas.</param>
        /// <param name="height">The height of the canvas.</param>
        public AppCanvas(int width, int height)
        {
            Current = this;
            Set(width, height);
        }

        /// <summary>
        /// Initializes or resets the canvas to the specified width and height, clearing any existing drawings.
        /// </summary>
        /// <param name="width">The width of the canvas in pixels.</param>
        /// <param name="height">The height of the canvas in pixels.</param>
        public void Set(int width, int height)
        {
            // Dispose old drawing resources if they exist
            graphics?.Dispose();
            bitmap?.Dispose();
            currentBrush?.Dispose();
            currentPen?.Dispose();

            // Create new drawing surface
            bitmap = new Bitmap(width, height);
            graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.White);

            Xpos = 0;
            Ypos = 0;

            // Create default pen/brush
            UpdateColour(Color.Black);
        }

        /// <summary>
        /// Sets the current pen color used for drawing using the specified RGB values.
        /// </summary>
        /// <param name="red">The red component of the color (0-255).</param>
        /// <param name="green">The green component of the color (0-255).</param>
        /// <param name="blue">The blue component of the color (0-255).</param>
        public void SetColour(int red, int green, int blue)
        {
            UpdateColour(Color.FromArgb(red, green, blue));
        }

        /// <summary>
        /// Updates shared pen/brush so drawing uses new colour.
        /// </summary>
        private void UpdateColour(Color c)
        {
            PenColour = c;

            currentPen?.Dispose();
            currentBrush?.Dispose();

            currentPen = new Pen(c, 1);
            currentBrush = new SolidBrush(c);
        }

        /// <summary>
        /// Moves the drawing cursor to the specified (x, y) coordinates without drawing.
        /// </summary>
        /// <param name="x">The X coordinate to move to.</param>
        /// <param name="y">The Y coordinate to move to.</param>
        public void MoveTo(int x, int y)
        {
            Xpos = x;
            Ypos = y;
        }

        /// <summary>
        /// Draws a line from the current cursor position to the specified (x, y) coordinates and updates the cursor position.
        /// </summary>
        /// <param name="x">The X coordinate to draw to.</param>
        /// <param name="y">The Y coordinate to draw to.</param>
        public void DrawTo(int x, int y)
        {
            graphics.DrawLine(currentPen, Xpos, Ypos, x, y);
            Xpos = x;
            Ypos = y;
        }

        /// <summary>
        /// Clears the canvas by filling it with a white background.
        /// </summary>
        public void Clear()
        {
            graphics.Clear(Color.White);
        }

        /// <summary>
        /// Resets the canvas to its initial state by clearing it, resetting the cursor position to (0, 0), and setting the pen color to black.
        /// </summary>
        public void Reset()
        {
            Clear();
            Xpos = 0;
            Ypos = 0;
            UpdateColour(Color.Black);
        }

        /// <summary>
        /// Draws a circle centered at the current cursor position with the specified radius.
        /// If <paramref name="filled"/> is true, the circle is filled; otherwise, only the outline is drawn.
        /// </summary>
        public void Circle(int radius, bool filled)
        {
            var rect = new Rectangle(Xpos - radius, Ypos - radius, radius * 2, radius * 2);

            if (filled)
                graphics.FillEllipse(currentBrush, rect);
            else
                graphics.DrawEllipse(currentPen, rect);
        }

        /// <summary>
        /// Draws a rectangle at the current cursor position with the specified width and height.
        /// If <paramref name="filled"/> is true, the rectangle is filled; otherwise, only the outline is drawn.
        /// </summary>
        public void Rect(int width, int height, bool filled)
        {
            var rect = new Rectangle(Xpos, Ypos, width, height);

            if (filled)
                graphics.FillRectangle(currentBrush, rect);
            else
                graphics.DrawRectangle(currentPen, rect);
        }

        /// <summary>
        /// Draws a triangle at the current cursor position with the specified width and height.
        /// </summary>
        public void Tri(int width, int height)
        {
            Point[] points =
            [
                new Point(Xpos, Ypos),
                new Point(Xpos + width, Ypos),
                new Point(Xpos + width / 2, Ypos - height)
            ];

            graphics.DrawPolygon(currentPen, points);
        }

        /// <summary>
        /// Draws the specified text at the current cursor position using the current pen color and a default font.
        /// </summary>
        public void WriteText(string text)
        {
            graphics.DrawString(text, new Font("Arial", 12), currentBrush, Xpos, Ypos);
        }

        /// <summary>
        /// Gets the underlying bitmap object representing the current state of the canvas.
        /// </summary>
        public object getBitmap()
        {
            return bitmap;
        }

        /// <summary>
        /// Sets the pixel at the given (x, y) coordinates.
        /// </summary>
        public void SetPixel(int x, int y, Color colour)
        {
            if (x >= 0 && x < bitmap.Width && y >= 0 && y < bitmap.Height)
                bitmap.SetPixel(x, y, colour);
        }

        /// <summary>
        /// Draws a line from the point (v1, v2) to the point (v3, v4) using the current pen color and width.
        /// </summary>
        public void Line(int v1, int v2, int v3, int v4)
        {
            graphics.DrawLine(currentPen, v1, v2, v3, v4);
        }
    }
}