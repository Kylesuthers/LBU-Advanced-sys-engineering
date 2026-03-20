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
            // evaluate expressions (like MyCircle)
            double w = MyExpressions.Evaluate(widthExpr);
            double h = MyExpressions.Evaluate(heightExpr);

            // reject decimals (same behaviour as before)
            if (w % 1 != 0 || h % 1 != 0)
                throw new CanvasException("Rect command does not accept decimal values.");

            width = (int)w;
            height = (int)h;

            if (width < 1 || height < 1)
                throw new CanvasException("Rect dimensions must be positive integers.");

            Canvas.Rect(width, height, false);
        }
    }
}