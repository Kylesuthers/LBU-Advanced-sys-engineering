using BOOSE;
using System.Diagnostics;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents the Circle command, which draws a circle
    /// using the provided radius at the current canvas position.
    /// </summary>
    public class MyCircle : CommandOneParameter
    {
        private string radiusExpr = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="MyCircle"/> class.
        /// </summary>
        public MyCircle() : base()
        {
        }

        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            radiusExpr = (paramList ?? string.Empty).Trim();
            Debug.WriteLine($"[MyCircle.Set] radiusExpr='{radiusExpr}'");
        }

        /// <summary>
        /// Checks that the parameters for the Circle command are valid.
        /// Throws a <see cref="CommandException"/> if the radius parameter is missing or invalid.
        /// </summary>
        /// <param name="parameterList">The list of parameters to check.</param>
        /// <exception cref="CommandException">Thrown when the radius parameter is missing or invalid.</exception>
        public override void CheckParameters(string[] parameterList)
        {
            radiusExpr = string.Join(" ", parameterList).Trim();

            if (string.IsNullOrWhiteSpace(radiusExpr))
                throw new CommandException("Circle command requires a radius parameter.");
        }

        /// <summary>
        /// Executes the Circle command, evaluating the radius expression and drawing a circle
        /// with the resulting radius at the current canvas position.
        /// </summary>
        public override void Execute()
        {
            Debug.WriteLine($"[MyCircle.Execute] radiusExpr='{radiusExpr}'");

            double radiusValue;

            if (double.TryParse(radiusExpr, out double literal))
            {
                radiusValue = literal;
            }
            else
            {
                try
                {
                    radiusValue = MyVariables.Get(radiusExpr);
                    Debug.WriteLine($"[MyCircle.Execute] radius from MyVariables = {radiusValue}");
                }
                catch
                {
                    radiusValue = MyExpressions.Evaluate(radiusExpr, Program as MyStoredProgram);
                    Debug.WriteLine($"[MyCircle.Execute] radius from MyExpressions = {radiusValue}");
                }
            }

            Debug.WriteLine($"[MyCircle.Execute] final radiusValue={radiusValue}");

            if (radiusValue < 1)
                throw new CanvasException("Circle radius must be positive");

            int radius = (int)System.Math.Round(radiusValue, MidpointRounding.AwayFromZero);

            Canvas.Circle(radius, false);
        }
    }
}