using BOOSE;
using System;
using System.Drawing;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents the MoveTo command, which simply moves the canvas cursor
    /// to a chosen X and Y position without drawing anything.
    /// </summary>
    public class MyMoveTo : CommandTwoParameters
    {
        private int x, y; // values set when the command is executed

        /// <summary>
        /// Initialises a new instance of the <see cref="MyMoveTo"/> class.
        /// This constructor is required so the command factory can create the command.
        /// </summary>
        public MyMoveTo() : base()
        {
            this.x = 0;
            this.y = 0;
        }

        /// <summary>
        /// Carries out the MoveTo command by checking the parameters,
        /// making sure they are suitable, and then updating the canvas cursor.
        /// </summary>
        /// <exception cref="CommandException">
        /// Thrown if double values are used or the coordinates are invalid.
        /// </exception>
        /// <exception cref="CanvasException">
        /// Thrown if the canvas bitmap cannot be accessed.
        /// </exception>
        /// <exception cref="StoredProgramException">
        /// Thrown if the coordinates fall outside the canvas area.
        /// </exception>
        public override void Execute()
        {
            // use the base class to handle initial parameter processing
            base.Execute();

            // MoveTo only accepts whole numbers
            if (IsDouble)
                throw new CommandException("MoveTo command does not accept decimal numbers.");

            // pull out the integer values
            x = paramsint[0];
            y = paramsint[1];

            // both values must be positive integers
            if (x < 0 || y < 0)
                throw new CommandException("MoveTo coordinates must not be a negative number.");

            if (x == 0 || y == 0)
                throw new CommandException("MoveTo coordinates must be over 0.");

            // confirm we can read the canvas bitmap
            if (Canvas.getBitmap() is not Bitmap bmp)
                throw new CanvasException("Canvas bitmap is unavailable or invalid.");

            // ensure the chosen coordinates are actually on the canvas
            if (x < 0 || x >= bmp.Width || y < 0 || y >= bmp.Height)
                throw new StoredProgramException($"Coordinates ({x},{y}) are out of bounds.");

            // finally, move the canvas cursor
            Canvas.MoveTo(x, y);
        }
    }
}
