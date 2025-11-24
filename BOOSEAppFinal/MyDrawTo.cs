using BOOSE;
using System.Drawing;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Handles the <c>DrawTo</c> command, which draws a straight line
    /// from the canvas’s current position to a new set of X and Y coordinates.
    /// </summary>
    /// <remarks>
    /// This command updates the cursor position after drawing the line.
    /// It also checks that the supplied values are valid and within the
    /// canvas boundaries.
    /// </remarks>
    /// <seealso cref="CommandTwoParameters"/>
    public class MyDrawTo : CommandTwoParameters
    {
        /// <summary>
        /// Runs the <c>DrawTo</c> command by checking the parameters,
        /// making sure the new position is valid, and then drawing the line.
        /// </summary>
        /// <exception cref="CanvasException">
        /// Thrown if negative values are used, if doubles are supplied,
        /// or if the canvas bitmap cannot be accessed.
        /// </exception>
        /// <exception cref="StoredProgramException">
        /// Thrown when the requested drawing point is outside the canvas area.
        /// </exception>
        public override void Execute()
        {
            // Process parameters using the base behaviour
            base.Execute();

            int x = paramsint[0];
            int y = paramsint[1];

            if (x < 0 || y < 0)
                throw new CanvasException("Positive numbers only.");

            if (IsDouble)
                throw new CanvasException("DrawTo command does not accept decimal numbers.");

            // Safely obtain the bitmap ensuring proper type
            if (Canvas.getBitmap() is not Bitmap bmp)
                throw new CanvasException("Canvas bitmap is unavailable or invalid.");

            if (x < 0 || x >= bmp.Width || y < 0 || y >= bmp.Height)
                throw new StoredProgramException($"Coordinates ({x},{y}) are out of bounds.");

            Canvas.DrawTo(x, y);
        }
    }
}
