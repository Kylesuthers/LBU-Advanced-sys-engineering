using System;
using System.Data;
using System.Globalization;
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
        /// Useful for commands that do not pass a program reference.
        /// </summary>
        /// <param name="expr">The expression to evaluate.</param>
        /// <returns>The numeric result as a double.</returns>
        public static double Evaluate(string expr)
        {
            return Evaluate(expr, null);
        }

        /// <summary>
        /// Evaluates a mathematical expression string, replacing variables with their values.
        /// </summary>
        /// <param name="expr">The expression to evaluate.</param>
        /// <param name="program">Optional program context.</param>
        /// <returns>The result of the evaluated expression as a double.</returns>
        public static double Evaluate(string expr, MyStoredProgram? program)
        {
            if (string.IsNullOrWhiteSpace(expr))
                throw new Exception("Empty expression.");

            expr = Clean(expr);
            expr = ReplaceVariables(expr, program);

            // IMPORTANT: replace variable names before evaluation
            expr = ReplaceVariables(expr, program);

            try
            {
                var result = new DataTable().Compute(expr, "");
                return Convert.ToDouble(result, CultureInfo.InvariantCulture);
            }
            catch
            {
                throw new Exception($"Invalid expression, can't evaluate {expr}");
            }
        }

        /// <summary>
        /// Cleans raw expression text before evaluation.
        /// </summary>
        private static string Clean(string expr)
        {
            expr = expr.Trim();
            expr = expr.Trim(',');

            while (expr.StartsWith("(") && expr.EndsWith(")") && expr.Length > 2)
            {
                expr = expr[1..^1].Trim();
            }

            return expr;
        }

        /// <summary>
        /// Replaces variable names in the expression with their numeric values.
        /// </summary>
        private static string ReplaceVariables(string expr, MyStoredProgram? program)
        {
            foreach (var pair in MyVariables.All)
            {
                string name = pair.Key.Trim().ToLower();
                double value = pair.Value;

                expr = Regex.Replace(
                    expr,
                    $@"\b{name}\b",
                    value.ToString(CultureInfo.InvariantCulture),
                    RegexOptions.IgnoreCase
                );
            }

            return expr;
        }
    }
}