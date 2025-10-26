using BOOSE;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSEAppFinal
{
    internal class AppCanvas : ICanvas
    {
        Bitmap CanvasBitmap;
        Graphics g;
        private int xPos, yPos; // Current position of the "pen"
        Pen Pen;


        public AppCanvas(int xsize, int ysize)
        {
            CanvasBitmap = new Bitmap(xsize, ysize);
            g = Graphics.FromImage(CanvasBitmap);
            xPos = 250;
            yPos = 250;
            Pen = new Pen(Color.RebeccaPurple);
            
        }
        public int Xpos 
        { 
            get => xPos;
            set => xPos = value;
        }
        public int XPos { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public int YPos 
        { 
            get => yPos; 
            set => yPos = value; }
        public int Ypos { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Color PenColour 
        { 
            get => PenColour;
           set => PenColour = value; }
        object ICanvas.PenColour { get => PenColour; set => throw new NotImplementedException(); }

        public void Circle(int radius, bool filled)
        {
            g.DrawEllipse(Pen, xPos - radius, yPos - radius, radius * 2, radius * 2);   

        }

        public void Clear()
        {
            throw new NotImplementedException();
        }

        public void DrawTo(int x, int y)
        {
            throw new NotImplementedException();
        }

        public object getBitmap()
        {
            return CanvasBitmap;
            throw new NotImplementedException();
        }

        public void MoveTo(int x, int y)
        {
            xPos = x;
            yPos = y;
        }

        public void Rect(int width, int height, bool filled)
        {
            Rectangle rect = new Rectangle(xPos, yPos, width, height);
            {
                g.DrawRectangle(Pen, rect);
            }
        }

        public void Reset()
        {
            xPos = 100;
            yPos = 100;
        }

        public void Set(int width, int height)
        {
            throw new NotImplementedException();
        }

        public void SetColour(int red, int green, int blue)
        {
            Pen.Color = Color.FromArgb(red, green, blue);
        }

        public void Tri(int width, int height)
        {
            throw new NotImplementedException();
        }

        public void WriteText(string text)
        {
            throw new NotImplementedException();
        }
    }
}
