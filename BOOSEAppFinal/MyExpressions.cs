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
        /// Evaluates a mathematical expression string, replacing variables with their values.
        /// </summary>
        /// <param name="expr">The expression to evaluate.</param>
        /// <returns>The result of the evaluated expression as a double.</returns>
        /// <exception cref="Exception">Thrown when the expression is empty or invalid.</exception>
        public static double Evaluate(string expr)
        {
            if (string.IsNullOrWhiteSpace(expr))
                throw new Exception("Empty expression.");

            // Clean the incoming expression
            expr = Clean(expr);

            // DEBUG: Show raw cleaned text
            Console.WriteLine($"[DEBUG] Evaluating expression (cleaned): '{expr}'");

            // Replace variable names with their numeric values
            expr = ReplaceVariables(expr);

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
                expr = expr.Substring(1, expr.Length - 2).Trim();
            }

            return expr;
        }

        private static string ReplaceVariables(string expr)
        {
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
