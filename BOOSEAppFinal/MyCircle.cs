using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents the Circle command, which drawing a circle
    /// using the provided radius at the current canvas position.
    /// </summary>
    public class MyCircle : CommandOneParameter
    {
        /// <summary>
        /// Holds the radius value after the parameters have been processed.
        /// </summary>
        private int radius;

        // store expression for variable/expression support
        private string radiusExpr = "";

        /// <summary>
        /// Creates a new instance of <see cref="MyCircle"/>. 
        /// </summary>
        public MyCircle() : base()
        {
        }

        /// <summary>
        /// Checks that only one parameter was provided for radius.
        /// </summary>
        /// <param name="parameterList">The parameter(s) the user entered.</param>
        /// <exception cref="CommandException">
        /// Thrown if the user provides anything other than one parameter.
        /// </exception>
        public override void CheckParameters(string[] parameterList)
        {
            // Keep the text for expression evaluation
            radiusExpr = string.Join(" ", parameterList).Trim();
            base.CheckParameters(parameterList);

            if (parameterList.Length != 1)
                throw new CommandException("Circle command requires only one parameter.");
        }

        /// <summary>
        /// Runs the Circle command.  
        /// Checks the parameter is valid, then draws a circle
        /// at the pens current position.
        /// </summary>
        /// <exception cref="CanvasException">
        /// Thrown if the user tries to use a double value, or 
        /// if the radius is not a positive whole number.
        /// </exception>
        public override void Execute()
        {
            // Run base BOOSE parameter logic
            base.Execute();

            // evaluate expressions and variable names
            double value = MyExpressions.Evaluate(radiusExpr);

            if (value % 1 != 0)
                throw new CanvasException("Circle command does not accept numbers with a decimal.");

            radius = (int)value;

            if (radius < 1)
                throw new CanvasException("Circle radius must be a positive number.");

            Canvas.Circle(radius, false);
        }
    }
}
