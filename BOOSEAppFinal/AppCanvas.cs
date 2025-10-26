using BOOSE;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace BOOSEAppFinal
{
    internal class AppCanvas : ICanvas
    {
        Bitmap CanvasBitmap;
        Graphics g;
        private int xPos, yPos;
        Pen Pen;
        private Color penColour;

        public AppCanvas(int xsize, int ysize)
        {
            CanvasBitmap = new Bitmap(xsize, ysize);
            g = Graphics.FromImage(CanvasBitmap);
            g.Clear(Color.Transparent);
            Xpos = 100;
            Ypos = 100;
            Pen = new Pen(Color.Black);
        }

        public int Xpos { get => xPos; set => xPos = value; }
        public int Ypos { get => yPos; set => yPos = value; }

        public object PenColour
        {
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
                    throw new ArgumentException("PenColour must be a System.Drawing.Color");
                }
            }
        }

        public void Set(int width, int height)
        {
            throw new NotImplementedException();
        }

        public void SetColour(int red, int green, int blue)
        {
            PenColour = Color.FromArgb(red, green, blue);
        }


        public void MoveTo(int x, int y)
        {
            Xpos = x;
            Ypos = y;
        }

        public void DrawTo(int x, int y)
        {
            throw new NotImplementedException();
        }

        public void Clear()
        {
            g.Clear(Color.Transparent);
        }

        public void Reset()
        {
            Xpos = 100;
            Ypos = 100;
        }
        public void Circle(int radius, bool filled)
        {
            g.DrawEllipse(Pen, Xpos, Ypos, radius * 2, radius * 2);
        }

        public void Rect(int width, int height, bool filled)
        {
            g.DrawRectangle(new Pen((Color)PenColour), Xpos, Ypos, width, height);
        }

        public void Tri(int width, int height)
        {
            throw new NotImplementedException(); 
        }


        public void WriteText(string text)
        {
            throw new NotImplementedException();
            
        }

        public object getBitmap()
        {
            return CanvasBitmap;
        }


    }
}
