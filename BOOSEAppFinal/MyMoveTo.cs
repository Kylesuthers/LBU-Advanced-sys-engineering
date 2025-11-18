using BOOSE;
using System;

namespace BOOSEAppFinal
{
    public class MyMoveTo : CommandTwoParameters
    {
        
        private int x, y; // parameters after execution

        /// <summary>
        /// Blank constructor for factory instantiation
        /// </summary>
        public MyMoveTo() : base()
        {
            // initialize x and y to zero
            this.x = 0;
            this.y = 0;
        }

        public override void Execute()
        {
            //  call base execute to process parameters
            base.Execute();

            // check for double parameters
            if (IsDouble)
                throw new CommandException("MoveTo command doesn't accept double parameters.");

            // assign x and y from parameters
            x = paramsint[0];
            y = paramsint[1];

            // validate x and y
            if (x < 0 || y < 0)
                throw new CommandException("MoveTo coordinates must be non-negative integers.");

            // ensure zero is not used as must be a positive integer
            if (x == 0 || y == 0 )
                throw new CommandException("MoveTo coordinates must be positive integers.");

            // Safely obtain the bitmap ensuring proper type
            if (Canvas.getBitmap() is not Bitmap bmp)
                throw new CanvasException("Canvas bitmap is unavailable or invalid.");

            if (x < 0 || x >= bmp.Width || y < 0 || y >= bmp.Height)
            {
                throw new StoredProgramException($"Coordinates ({x},{y}) are out of bounds.");
            }


            // Move to the coordinates
            Canvas.MoveTo(x, y);
        }
    }
}
