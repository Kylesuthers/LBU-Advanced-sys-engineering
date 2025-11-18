using BOOSE;
using System.Drawing;

namespace BOOSEAppFinal
{
    public class MyDrawTo : CommandTwoParameters
    {
        public override void Execute()
        {
            base.Execute();

            int x = paramsint[0];
            int y = paramsint[1];

            if (x < 0 || y < 0)
                throw new CanvasException("Positive numbers only.");

            if (IsDouble)
                throw new CanvasException("DrawTo command doesn't accept double parameters.");

            // Safely obtain the bitmap ensuring proper type
            if (Canvas.getBitmap() is not Bitmap bmp)
                throw new CanvasException("Canvas bitmap is unavailable or invalid.");

            if (x < 0 || x >= bmp.Width || y < 0 || y >= bmp.Height)
            {
                throw new StoredProgramException($"Coordinates ({x},{y}) are out of bounds.");
            }

            Canvas.DrawTo(x, y);
        }
    }
}
