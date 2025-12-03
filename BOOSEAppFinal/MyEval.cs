using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Handles assignment statements such as:
    ///     width = 2*radius
    ///     number = number + 1
    /// 
    /// This is the tiny-BOOSE replacement for the original BOOSE Eval behaviour.
    /// It does not use BOOSE.Evaluation, because assignment is not a declaration.
    /// Instead, it simply evaluates the right-hand expression using MyExpressions
    /// and stores the result in MyVariables.
    /// </summary>
    public class MyEval : MyCommand
    {
        private string target = string.Empty;
        private string expression = string.Empty;

        /// <summary>
        /// Extracts the target variable and the expression to evaluate.
        /// Handles input like:
        ///     width = 2*radius
        ///     total = height + width
        /// </summary>
        public override void CheckParameters(string[] parameters)
        {
            // Rebuild full assignment text
            string line = string.Join(" ", parameters);

            if (!line.Contains('='))
                throw new CommandException("Assignment must contain '=' (example: x = 2*radius).");

            var parts = line.Split('=', System.StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 2)
                throw new CommandException("Invalid assignment format. Use: x = expression");

            target = parts[0].Trim();
            expression = parts[1].Trim();
        }

        /// <summary>
        /// Evaluates the expression on the right-hand side and stores it
        /// into the tiny BOOSE variable table (MyVariables).
        /// </summary>
        public override void Execute()
        {
            if (!CanRun)
                return;

            // Evaluate using your tiny expression evaluator
            double result = MyExpressions.Evaluate(expression);

            // Store into tiny BOOSE variable table
            MyVariables.Set(target, result);
        }
    }
}
