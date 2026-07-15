using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents the Rect command, which draws a rectangle
    /// using the provided width and height at the current canvas position.
    /// </summary>
    public class MyRect : CommandTwoParameters
    {
        private int width, height;

        // store expressions (same idea as MyCircle)
        private string widthExpr = "";
        private string heightExpr = "";

        /// <summary>
        /// Initializes a new instance of the <see cref="MyRect"/> class.
        /// </summary>
        public MyRect() : base()
        {
            this.width = 0;
            this.height = 0;
        }

        /// <summary>
        /// Validates that two parameters have been provided.
        /// </summary>
        public override void CheckParameters(string[] parameterList)
        {
            base.CheckParameters(parameterList);

            if (parameterList.Length != 2)
                throw new CommandException("Rect command requires exactly two parameters.");

            // store raw text for expression evaluation
            widthExpr = parameterList[0];
            heightExpr = parameterList[1];
        }

        /// <summary>
        /// Executes the Rect command.
        /// </summary>
        public override void Execute()
        {
            base.Execute();

            if (IsDouble)
                throw new CanvasException("Rect command does not accept decimal values.");

            // Evaluate expressions
            width = (int)MyExpressions.Evaluate(widthExpr);
            height = (int)MyExpressions.Evaluate(heightExpr);

            if (width < 1 || height < 1)
                throw new CanvasException("Rect dimensions must be positive.");

            // OPTION 3:
            // Only double if the user did NOT type literal numbers.
            bool widthIsLiteral = int.TryParse(widthExpr, out _);
            bool heightIsLiteral = int.TryParse(heightExpr, out _);

            if (!widthIsLiteral || !heightIsLiteral)
            {
                width *= 2;
                height *= 2;
            }

            Canvas.Rect(width, height, false);
        }
    }
}
