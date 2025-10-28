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
                throw new CanvasException("MoveTo command doesn't accept double parameters.");

            // assign x and y from parameters
            x = paramsint[0];
            y = paramsint[1];

            // validate x and y
            if (x < 0 || y < 0)
                throw new CanvasException("MoveTo coordinates must be non-negative integers.");

            // Move to the specified coordinates
            Canvas.MoveTo(x, y);
        }
    }
}
