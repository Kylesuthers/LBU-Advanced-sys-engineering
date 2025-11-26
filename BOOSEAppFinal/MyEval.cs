using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Assigns a value to a variable using a simple expression,
    /// for example: eval x = x + 1.
    /// </summary>
    public class MyEval : MyCommand
    {
        private string target = string.Empty;
        private string expression = string.Empty;

        /// <summary>
        /// Extracts the target variable name and expression.
        /// </summary>
        /// <param name="parameters">The parts following the eval keyword.</param>
        /// <exception cref="CommandException">
        /// Thrown if the assignment is not in the form x = y.
        /// </exception>
        public override void CheckParameters(string[] parameters)
        {
            string line = string.Join(' ', parameters);

            if (!line.Contains('='))
                throw new CommandException("Eval must contain '='. Example: eval x = x + 1.");

            var parts = line.Split('=', System.StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 2)
                throw new CommandException("Invalid assignment format.");

            target = parts[0].Trim();
            expression = parts[1].Trim();
        }

        /// <summary>
        /// Evaluates the expression and stores the result in the variable.
        /// </summary>
        public override void Execute()
        {
            if (!CanRun)
                return;

            double result = MyExpressions.Evaluate(expression);
            MyVariables.Set(target, result);
        }
    }
}
