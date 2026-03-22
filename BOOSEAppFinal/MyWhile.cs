using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Custom implementation of a WHILE loop.
    /// Replaces the BOOSE While command.
    /// </summary>
    public class MyWhile : Command
    {
        private string condition = "";

        /// <summary>
        /// Sets the program and condition parameter for the MyWhile command.
        /// </summary>
        /// <param name="program">The stored program to associate with this command.</param>
        /// <param name="paramList">The condition string to evaluate for the while loop.</param>
        /// <exception cref="CommandException">Thrown if the condition is missing or invalid.</exception>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
            condition = (paramList ?? "").Trim();

            if (string.IsNullOrWhiteSpace(condition))
                throw new CommandException("While requires a condition.");
        }

        /// <summary>
        /// Executes the while loop command. Evaluates the loop condition and, if false,
        /// skips to the command after the matching <see cref="MyEnd"/>. Throws an exception
        /// if no matching end is found or if the program is not a <see cref="MyStoredProgram"/>.
        /// </summary>
        public override void Execute()
        {
            if (Program is not MyStoredProgram p)
                throw new StoredProgramException("MyWhile requires MyStoredProgram.");

            bool result = EvaluateCondition(condition);

            if (result)
                return;

            int current = p.PC;
            int depth = 0;

            for (int i = current + 1; i < p.Commands.Count; i++)
            {
                string typeName = p.Commands[i].GetType().Name;

                if (typeName == nameof(MyWhile))
                {
                    depth++;
                }
                else if (typeName == nameof(MyEnd))
                {
                    if (depth == 0)
                    {
                        p.Jump(i + 1);
                        return;
                    }

                    depth--;
                }
            }

            throw new StoredProgramException("While without matching end while.");
        }

        static private bool EvaluateCondition(string text)
        {
            string[] operators = { "<=", ">=", "==", "!=", "<", ">" };

            foreach (string op in operators)
            {
                int index = text.IndexOf(op);

                if (index > -1)
                {
                    string left = text.Substring(0, index).Trim();
                    string right = text.Substring(index + op.Length).Trim();

                    double leftValue = MyExpressions.Evaluate(left);
                    double rightValue = MyExpressions.Evaluate(right);

                    return op switch
                    {
                        "<" => leftValue < rightValue,
                        ">" => leftValue > rightValue,
                        "<=" => leftValue <= rightValue,
                        ">=" => leftValue >= rightValue,
                        "==" => leftValue == rightValue,
                        "!=" => leftValue != rightValue,
                        _ => false
                    };
                }
            }

            throw new CommandException("Invalid while condition.");
        }

        /// <summary>
        /// Checks the parameters for the MyWhile command.
        /// </summary>
        /// <param name="parameter">The parameters to check.</param>
        public override void CheckParameters(string[] parameter)
        {
        }

        /// <summary>
        /// Evaluates the current while loop condition using the previously set condition string.
        /// </summary>
        /// <returns>
        /// <c>true</c> if the condition evaluates to true; otherwise, <c>false</c>.
        /// </returns>
        public bool EvaluateCondition()
        {
            return EvaluateCondition(condition);
        }
    }
}