using System;
using System.Data;
using System.Text.RegularExpressions;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Provides methods for evaluating mathematical expressions with variable substitution.
    /// </summary>
    public static class MyExpressions
    {
        /// <summary>
        /// Evaluates an expression using the global <see cref="MyVariables"/> table.
        /// Useful for commands that don't pass a program reference (e.g. drawing commands).
        /// </summary>
        /// <param name="expr">The expression to evaluate.</param>
        /// <returns>The numeric result as a double.</returns>
        public static double Evaluate(string expr)
        {
            return Evaluate(expr, null);
        }

        /// <summary>
        /// Evaluates a mathematical expression string, replacing variables with their values.
        /// If <paramref name="program"/> is supplied, it can be used to resolve variables (future-proof);
        /// otherwise it falls back to <see cref="MyVariables"/>.
        /// </summary>
        /// <param name="expr">The expression to evaluate.</param>
        /// <param name="program">Optional program context.</param>
        /// <returns>The result of the evaluated expression as a double.</returns>
        /// <exception cref="Exception">Thrown when the expression is empty or invalid.</exception>
        public static double Evaluate(string expr, MyStoredProgram? program)
        {
            if (string.IsNullOrWhiteSpace(expr))
                throw new Exception("Empty expression.");

            // Clean the incoming expression
            expr = Clean(expr);

            // DEBUG: Show raw cleaned text
            Console.WriteLine($"[DEBUG] Evaluating expression (cleaned): '{expr}'");

            // Replace variable names with their numeric values
            expr = ReplaceVariables(expr, program);

            // DEBUG: Show expression after variable replacement
            Console.WriteLine($"[DEBUG] Evaluating expression (resolved): '{expr}'");

            try
            {
                var result = new DataTable().Compute(expr, "");
                return Convert.ToDouble(result);
            }
            catch
            {
                throw new Exception($"Invalid expression, can't evaluate {expr}");
            }
        }

        private static string Clean(string expr)
        {
            // Trim whitespace + CRLF
            expr = expr.Trim();

            // Remove stray commas at ends
            expr = expr.Trim(',');

            // Strip surrounding parentheses like (radius)
            while (expr.StartsWith("(") && expr.EndsWith(")") && expr.Length > 2)
            {
                expr = expr[1..^1].Trim();
            }

            return expr;
        }

        private static string ReplaceVariables(string expr, MyStoredProgram? program)
        {
            // NOTE:
            // For now we replace using MyVariables.All.
            // (In a later step we can sync program variables into MyVariables, or add enumeration to program.)
            foreach (var pair in MyVariables.All)
            {
                string name = pair.Key;
                double value = pair.Value;

                // Whole-word replacement only
                expr = Regex.Replace(
                    expr,
                    $@"\b{name}\b",
                    value.ToString(),
                    RegexOptions.IgnoreCase
                );
            }

            return expr;
        }
    }
}
