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

        public MyCircle() : base()
        {
        }

        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            radiusExpr = (paramList ?? string.Empty).Trim();
            Debug.WriteLine($"[MyCircle.Set] radiusExpr='{radiusExpr}'");
        }

        public override void CheckParameters(string[] parameterList)
        {       
            radiusExpr = string.Join(" ", parameterList).Trim();

            if (string.IsNullOrWhiteSpace(radiusExpr))
                throw new CommandException("Circle command requires a radius parameter.");
        }

        public override void Execute()
        {   
            Debug.WriteLine($"[MyCircle.Execute] radiusExpr='{radiusExpr}'");

            double radiusValue = MyExpressions.Evaluate(radiusExpr, Program as MyStoredProgram);
            Debug.WriteLine($"[MyCircle.Execute] evaluated radiusValue={radiusValue}");

            if (radiusValue < 1)
                throw new CanvasException("Circle radius must be positive");

            int radius = (int)System.Math.Round(radiusValue, MidpointRounding.AwayFromZero);

            Canvas.Circle(radius, false);
        }
    }
}