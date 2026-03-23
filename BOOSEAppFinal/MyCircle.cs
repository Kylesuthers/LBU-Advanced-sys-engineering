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

        // Store expression for variable/expression support.
        private string radiusExpr = "";

        /// <summary>
        /// Creates a new instance of <see cref="MyCircle"/>.
        /// </summary>
        public MyCircle() : base()
        {
        }

        /// <summary>
        /// Checks and captures the radius expression.
        /// Supports spaced expressions such as <c>count * 10</c>.
        /// </summary>
        /// <param name="parameterList">The parameter tokens the user entered.</param>
        /// <exception cref="CommandException">
        /// Thrown if no radius expression is provided.
        /// </exception>
        public override void CheckParameters(string[] parameterList)
        {
            // Accept expressions with spaces (e.g. "count * 10").
            radiusExpr = string.Join(" ", parameterList).Trim();

            if (string.IsNullOrWhiteSpace(radiusExpr))
                throw new CommandException("Circle command requires a radius parameter.");
        }

        /// <summary>
        /// Runs the Circle command.
        /// Checks the parameter is valid, then draws a circle
        /// at the pens current position.
        /// </summary>
        /// <exception cref="CanvasException">
        /// Thrown if the radius is not a positive whole number.
        /// </exception>
        public override void Execute()
        {
            double value;

            if (MyVariables.Exists(radiusExpr))
                value = MyVariables.Get(radiusExpr);
            else
                value = MyExpressions.Evaluate(radiusExpr);

            if (value % 1 != 0)
                throw new CanvasException("Circle command does not accept decimal values.");

            radius = (int)value;

            if (radius < 1)
                throw new CanvasException("Circle radius must be a positive number.");

            Canvas.Circle(radius, false);
        }
    }
}
