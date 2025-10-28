using BOOSE;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace BOOSEAppFinal
{
    public class AppCanvas : ICanvas
    {
        // The bitmap representing the canvas.
        Bitmap CanvasBitmap;
        Graphics g;
        private int xPos, yPos;
        Pen Pen;
        private Color penColour;

        public AppCanvas(int xsize, int ysize)
        {
            // Initialize the canvas with given size, set up graphics and pen.
            CanvasBitmap = new Bitmap(xsize, ysize);
            g = Graphics.FromImage(CanvasBitmap);
            g.Clear(Color.Transparent);
            Pen = new Pen(Color.Black);
        }
            

        public int Xpos { get => xPos; set => xPos = value; }
        public int Ypos { get => yPos; set => yPos = value; }

        public object PenColour
        {
            // Get and set the pen colour.
            get => penColour;
            set
            {
                if (value is Color color)
                {
                    penColour = color;
                    Pen.Color = color;
                }
                else
                {
                    throw new ArgumentException("the pen colour must be known colour");
                }
            }
        }

        public void Set(int width, int height)
        {
            // unknown use case
            throw new NotImplementedException();
        }

        public void SetColour(int red, int green, int blue)
        {
            // Set the pen colour using RGB values.
            PenColour = Color.FromArgb(red, green, blue);
        }

        public void MoveTo(int x, int y)
        {
            // Just update the current position.
            Xpos = x;
            Ypos = y;
        }

        public void DrawTo(int x, int y)
        {
            // Draw a line from the current position to the target, then update the position.
            g.DrawLine(Pen, Xpos, Ypos, x, y);
            Xpos = x;
            Ypos = y;

        }

        public void Clear()
        {
            // Clear the canvas to transparent.
            g.Clear(Color.Transparent);
        }

        public void Reset()
        {
            // Reset back to canvas center
            Xpos = CanvasBitmap.Width / 2;
            Ypos = CanvasBitmap.Height / 2;
        }

        public void Circle(int radius, bool filled)
        {
            // Draw a circle at the current position with given radius, filled or not.
            int diameter = radius * 2;
            int left = Xpos - radius;
            int top = Ypos - radius;

            if (filled)
            {
                using (var brush = new SolidBrush(Pen.Color))
                {
                    g.FillEllipse(brush, left, top, diameter, diameter);
                }
            }
            else
            {
                g.DrawEllipse(Pen, left, top, diameter, diameter);
            }
        }

        public void Rect(int width, int height, bool filled)
        {
            // Draw a rectangle at the current position with given width and height, filled or not.
            if (filled)
            {
                using var brush = new SolidBrush(Pen.Color);
                g.FillRectangle(brush, Xpos, Ypos, width, height);
            }
            else
            {
                g.DrawRectangle(Pen, Xpos, Ypos, width, height);
            }
        }

        public void Tri(int width, int height)
        {
            // unknown use case
            throw new NotImplementedException(); 
        }

        public void WriteText(string text)
        {
            // unknown use case
            throw new NotImplementedException();
        }

        public object getBitmap()
        {
            // Return the bitmap representing the canvas.
            return CanvasBitmap;
        }
    }
}
