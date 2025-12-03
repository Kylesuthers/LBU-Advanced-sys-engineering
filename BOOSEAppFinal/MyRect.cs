using BOOSE;
using System;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents the Rect command, which draws a rectangle
    /// using the provided width and height at the current canvas position.
    /// </summary>
    public class MyRect : CommandTwoParameters
    {
        /// <summary>
        /// Stores the width and height values after parameter execution.
        /// </summary>
        private int width, height;

        /// <summary>
        /// Initialises a new instance of the <see cref="MyRect"/> class
        /// for use by the command factory.
        /// </summary>
        public MyRect() : base()
        {
            this.width = 0;
            this.height = 0;
        }

        /// <summary>
        /// Executes the Rect command by validating parameters and drawing
        /// an unfilled rectangle on the canvas.
        /// </summary>
        public override void Execute()
        {
            // Process parameters using BOOSE base logic
            base.Execute();

            // Check for invalid double-type parameters
            if (IsDouble)
                throw new CanvasException("Rect command does not accept double parameters.");

            // Extract width and height from parsed integers
            width = paramsint[0];
            height = paramsint[1];

            // Ensure the dimensions are positive
            if (width < 1 || height < 1)
                throw new CanvasException("Rect dimensions must be positive integers.");

            // Draw the rectangle (false = not filled)
            Canvas.Rect(width, height, false);
        }

        /// <summary>
        /// Validates that two parameters have been provided for the Rect command.
        /// </summary>
        /// <param name="parameterList">The list of parameters supplied by the user.</param>
        public override void CheckParameters(string[] parameterList)
        {
            // Use base method to perform BOOSE default checks
            base.CheckParameters(parameterList);

            if (parameterList.Length != 2)
                throw new CommandException("Rect command requires exactly two parameters.");
        }
    }
}
