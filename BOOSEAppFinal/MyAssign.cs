using System;
using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Handles assignment statements in the BOOSE language, such as:
    ///     x = 5 + 2
    ///     total = radius * 3
    ///     value = nums[3] + width
    /// 
    /// This replaces BOOSE's internal Evaluation class but without any of the
    /// restrictions present in the original DLL.
    /// </summary>
    public class MyAssign : MyCommand
    {
        private string targetName = string.Empty;
        private string expression = string.Empty;

        /// <summary>
        /// Extracts the variable name and expression from a single-line assignment.
        /// Example:
        ///     radius = width * 2
        /// </summary>
        public override void CheckParameters(string[] parameters)
        {
            // Rebuild the full line (CommandFactory passes parameters split)
            string line = string.Join(" ", parameters);

            if (!line.Contains("="))
                throw new CommandException("Assignment must contain '='.");

            var parts = line.Split('=', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 2)
                throw new CommandException("Invalid assignment syntax. Use: x = expression");

            targetName = parts[0].Trim();
            expression = parts[1].Trim();

            if (string.IsNullOrEmpty(targetName))
                throw new CommandException("Left-hand side of assignment cannot be empty.");
        }

        /// <summary>
        /// Executes the assignment:
        ///  - evaluates the expression
        ///  - creates or updates the stored variable
        /// </summary>
        public override void Execute()
        {
            if (!CanRun)
                return;

            // Evaluate the expression using your custom evaluator
            double value = MyExpressions.Evaluate(expression, Program);

            // See if the variable already exists
            if (Program.VariableExists(targetName))
            {
                var variable = Program.GetVariable(targetName);

                switch (variable)
                {
                    case MyInteger i:
                        i.Value = (int)value;
                        break;

                    case MyReal r:
                        r.Value = value;
                        break;

                    case MyArray a:
                        throw new CommandException("Cannot assign directly to an array variable. Use poke.");
                }
            }
            else
            {
                // Create new variable dynamically (unrestricted)
                // Decide integer vs real based on value type
                if (Math.Abs(value % 1) < 0.000001)
                {
                    Program.AddOrUpdateVariable(new MyInteger(targetName, (int)value));
                }
                else
                {
                    Program.AddOrUpdateVariable(new MyReal(targetName, value));
                }
            }
        }
    }
}
