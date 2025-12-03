using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Custom pen colour command that supports variables and expressions.
    /// Replaces the built-in BOOSE PenColour command.
    /// </summary>
    public class MyPenColour : CommandThreeParameters
    {
        private string rExpr = "";
        private string gExpr = "";
        private string bExpr = "";

        /// <summary>
        /// Initializes a new instance of the <see cref="MyPenColour"/> class.
        /// </summary>
        public MyPenColour() : base()
        {
        }

        /// <summary>
        /// Stores the raw parameters so expressions and variables can be evaluated.
        /// </summary>
        public override void CheckParameters(string[] parameterList)
        {
            if (parameterList.Length != 3)
                throw new CommandException("PenColour requires exactly 3 parameters (r, g, b).");

            rExpr = parameterList[0];
            gExpr = parameterList[1];
            bExpr = parameterList[2];

            base.CheckParameters(parameterList);
        }

        /// <summary>
        /// Evaluates the expressions and sets the pen colour.
        /// </summary>
        public override void Execute()
        {
            base.Execute();

            int r = (int)MyExpressions.Evaluate(rExpr);
            int g = (int)MyExpressions.Evaluate(gExpr);
            int b = (int)MyExpressions.Evaluate(bExpr);

            if (r < 0 || r > 255 || g < 0 || g > 255 || b < 0 || b > 255)
                throw new CanvasException("PenColour values must be between 0 and 255.");

            Canvas.SetColour(r, g, b);
        }
    }
}
