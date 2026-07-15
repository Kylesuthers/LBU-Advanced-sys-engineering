using BOOSE;
using System.Globalization;
using System.Text;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents a command that writes the result of an expression or variable to the current canvas.
    /// </summary>
    public class MyWrite : Command
    {
        private string expr = "";

        /// <summary>
        /// Sets the command parameters.
        /// </summary>
        /// <param name="program">The stored program context.</param>
        /// <param name="paramList">The parameter list as a string.</param>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
            expr = paramList.Trim();
        }

        /// <summary>
        /// Executes the write command, outputting the evaluated expression or variable value.
        /// </summary>
        public override void Execute()
        {
            if (AppCanvas.Current == null)
                throw new CommandException("Canvas is not available.");

            string output;

            if (ContainsStringLiteral(expr))
            {
                output = EvaluateTextExpression(expr);
            }
            else if (MyVariables.Exists(expr))
            {
                output = MyVariables.Get(expr).ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                double value = MyExpressions.Evaluate(expr);
                output = value.ToString(CultureInfo.InvariantCulture);
            }

            AppCanvas.Current.WriteText(output);
        }

        private static bool ContainsStringLiteral(string expression)
        {
            return expression.Contains('\"');
        }

        private string EvaluateTextExpression(string expression)
        {
            var parts = expression.Split('+', System.StringSplitOptions.RemoveEmptyEntries);
            var builder = new StringBuilder();

            foreach (var part in parts)
            {
                string token = part.Trim();

                if (token.Length >= 2 && token.StartsWith('\"') && token.EndsWith('\"'))
                {
                    builder.Append(token[1..^1]);
                    continue;
                }

                if (MyVariables.Exists(token))
                {
                    builder.Append(MyVariables.Get(token).ToString(CultureInfo.InvariantCulture));
                    continue;
                }

                builder.Append(MyExpressions.Evaluate(token).ToString(CultureInfo.InvariantCulture));
            }

            return builder.ToString();
        }

        /// <summary>
        /// Checks the parameters for the command.
        /// </summary>
        /// <param name="parameter">The parameters as an array of strings.</param>
        public override void CheckParameters(string[] parameter)
        {
        }
    }
}