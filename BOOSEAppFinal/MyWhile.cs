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

        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
            condition = (paramList ?? "").Trim();

            if (string.IsNullOrWhiteSpace(condition))
                throw new CommandException("While requires a condition.");
        }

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

        private bool EvaluateCondition(string text)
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

        public override void CheckParameters(string[] parameter)
        {
        }

        // Allow MyEnd to call this to re-evaluate the loop condition.
        public bool EvaluateCondition()
        {
            return EvaluateCondition(condition);
        }
    }
}