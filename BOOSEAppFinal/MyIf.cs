using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents the <c>if</c> command and controls conditional branching.
    /// </summary>
    public class MyIf : Command
    {
        private string condition = "";

        /// <summary>
        /// Sets the condition used by the <c>if</c> command.
        /// </summary>
        /// <param name="program">The stored program that owns this command.</param>
        /// <param name="paramList">The condition text supplied to the command.</param>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
            condition = (paramList ?? "").Trim();

            if (string.IsNullOrWhiteSpace(condition))
                throw new CommandException("If requires a condition.");
        }

        /// <summary>
        /// Executes the <c>if</c> command and jumps past the matching <c>else</c> or <c>end if</c> when false.
        /// </summary>
        public override void Execute()
        {
            if (Program is not MyStoredProgram p)
                throw new StoredProgramException("MyIf requires MyStoredProgram.");

            bool result = EvaluateCondition(condition);

            if (result)
                return;

            int current = p.PC;
            int depth = 0;

            for (int i = current + 1; i < p.Commands.Count; i++)
            {
                string typeName = p.Commands[i].GetType().Name;

                if (typeName == nameof(MyIf))
                {
                    depth++;
                }
                else if (typeName == nameof(MyEndIf))
                {
                    if (depth == 0)
                    {
                        p.Jump(i + 1);
                        return;
                    }

                    depth--;
                }
                else if (typeName == nameof(MyElse) && depth == 0)
                {
                    p.Jump(i + 1);
                    return;
                }
            }

            throw new StoredProgramException("If without matching end if.");
        }

        /// <summary>
        /// Evaluates a relational condition used by the <c>if</c> command.
        /// </summary>
        /// <param name="text">The condition text to evaluate.</param>
        /// <returns><see langword="true"/> when the condition is satisfied; otherwise <see langword="false"/>.</returns>
        private bool EvaluateCondition(string text)
        {
            // check multi-char operators first, then single-char, include single '=' as equality
            string[] operators = { "<=", ">=", "==", "!=", "=", "<", ">" };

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
                        "="  => leftValue == rightValue,
                        "!=" => leftValue != rightValue,
                        _ => false
                    };
                }
            }

            throw new CommandException("Invalid if condition.");
        }

        /// <summary>
        /// Validates the command parameters for the <c>if</c> command.
        /// </summary>
        /// <param name="parameter">The parameter list to validate.</param>
        public override void CheckParameters(string[] parameter)
        {
        }
    }
}