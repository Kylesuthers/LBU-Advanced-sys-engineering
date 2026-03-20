using BOOSE;
using System.Drawing;

namespace BOOSEAppFinal
{
    /// <summary>
    /// MoveTo: moves the canvas cursor to (x,y) without drawing.
    /// Whole numbers only. Coordinates must be within the canvas bitmap bounds.
    /// </summary>
    public class MyMoveTo : CommandTwoParameters
    {
        /// <summary>
        /// Executes the MoveTo command, moving the canvas cursor to the specified (x, y) coordinates
        /// without drawing. Validates that coordinates are whole numbers, non-negative, and within
        /// the canvas bitmap bounds.
        /// </summary>
        public override void Execute()
        {
            // Let BOOSE parse parameters into paramsint[] and set IsDouble, etc.
            base.Execute();

            // MoveTo only accepts whole numbers
            if (IsDouble)
                throw new CommandException("MoveTo command does not accept decimal numbers.");

            // Expect exactly 2 integer parameters already parsed by the base class
            int x = paramsint[0];
            int y = paramsint[1];

            // No negatives
            if (x < 0 || y < 0)
                throw new CommandException("MoveTo coordinates must not be negative.");

            // Validate against the bitmap bounds (your BOOSE ICanvas exposes getBitmap())
            var bmpObj = Canvas?.getBitmap();
            if (bmpObj is not Bitmap bmp)
                throw new CanvasException("Canvas bitmap is unavailable or invalid.");

            if (x >= bmp.Width || y >= bmp.Height)
                throw new CommandException($"MoveTo coordinates ({x},{y}) are outside the canvas bounds ({bmp.Width}x{bmp.Height}).");

            // Move cursor
            Canvas.MoveTo(x, y);
        }
    }
}