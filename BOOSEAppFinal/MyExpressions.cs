using System;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Evaluates simple expressions such as 'x + 1'.
    /// </summary>
    public static class MyExpressions
    {
        /// <summary>
        /// Evaluates an expression and returns a real value.
        /// </summary>
        public static double Evaluate(string text)
        {
            text = text.Trim();
            var parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            // single number or variable
            if (parts.Length == 1)
                return MyVariables.Exists(parts[0]) ? MyVariables.Get(parts[0]) : double.Parse(parts[0]);

            // "a + b" style
            double left = Evaluate(parts[0]);
            string op = parts[1];
            double right = Evaluate(parts[2]);

            return op switch
            {
                "+" => left + right,
                "-" => left - right,
                "*" => left * right,
                "/" => right == 0 ? throw new DivideByZeroException("Cannot divide by zero.") : left / right,
                _ => throw new InvalidOperationException($"Unknown operator '{op}'."),
            };
        }
    }
}
