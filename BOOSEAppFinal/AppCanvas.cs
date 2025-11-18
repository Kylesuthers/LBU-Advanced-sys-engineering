using System.Drawing;
using BOOSE;

namespace BOOSEAppFinal
{
    public class AppCanvas : ICanvas
    {
        private Bitmap bitmap;
        private Graphics graphics;

        public int Xpos { get; set; }
        public int Ypos { get; set; }
        public object PenColour { get; set; } = Color.Black;

        public int Width => bitmap.Width;
        public int Height => bitmap.Height;

        public AppCanvas(int width, int height)
        {
            Set(width, height);
        }

        public void Set(int width, int height)
        {
            bitmap = new Bitmap(width, height);
            graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.White);
            Xpos = 0;
            Ypos = 0;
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
            using (var pen = new Pen((Color)PenColour))
            {
                graphics.DrawLine(pen, Xpos, Ypos, x, y);
            }
            Xpos = x;
            Ypos = y;
        }

        public void Clear()
        {
            graphics.Clear(Color.White);
        }

        public void Reset()
        {
            Clear();
            Xpos = 0;
            Ypos = 0;
            PenColour = Color.Black;
        }

        public void Circle(int radius, bool filled)
        {
            var rect = new Rectangle(Xpos - radius, Ypos - radius, radius * 2, radius * 2);
            if (filled)
                graphics.FillEllipse(new SolidBrush((Color)PenColour), rect);
            else
                graphics.DrawEllipse(new Pen((Color)PenColour), rect);
        }

        public void Rect(int width, int height, bool filled)
        {
            var rect = new Rectangle(Xpos, Ypos, width, height);
            if (filled)
                graphics.FillRectangle(new SolidBrush((Color)PenColour), rect);
            else
                graphics.DrawRectangle(new Pen((Color)PenColour), rect);
        }

        public void Tri(int width, int height)
        {
            Point[] points = {
                new Point(Xpos, Ypos),
                new Point(Xpos + width, Ypos),
                new Point(Xpos + width / 2, Ypos - height)
            };
            graphics.DrawPolygon(new Pen((Color)PenColour), points);
        }

        public void WriteText(string text)
        {
            graphics.DrawString(text, new Font("Arial", 12), new SolidBrush((Color)PenColour), Xpos, Ypos);
        }

        public object getBitmap()
        {
            return bitmap;
        }

        public void SetPixel(int v1, int v2, Color red)
        {
            throw new NotImplementedException();
        }

        public void Line(int v1, int v2, int v3, int v4)
        {
            throw new NotImplementedException();
        }
    }
}
