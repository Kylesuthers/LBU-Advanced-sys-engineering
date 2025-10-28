using BOOSE;
using System;

namespace BOOSEAppFinal
{
    public class MyRect : CommandTwoParameters
    {
        
        private int width, height; // parameters after execution

        /// <summary>
        /// Blank constructor for factory instantiation
        /// </summary>

        public MyRect() : base()
        {
            // initialize width and height to zero
            this.width = 0;
            this.height = 0;
        }

        public override void Execute()
        {
            //  call base execute to process parameters
            base.Execute();

            // check for double parameters
            if (IsDouble)
                throw new CanvasException("Rect command doesn't accept double parameters.");

            // assign width and height from parameters
            width = paramsint[0];
            height = paramsint[1];

            // validate width and height
            if (width < 1 || height < 1)
                throw new CanvasException("Rect dimensions must be positive integers.");

            Canvas.Rect(width, height, false); // false means not filled
        }

        public override void CheckParameters(string[] parameterList)
        {
            // call base check parameters
            base.CheckParameters(parameterList);

            // ensure exactly two parameters are provided
            if (parameterList.Length != 2)
                throw new CommandException("Rect command requires exactly two parameters.");
        }
    }
}
