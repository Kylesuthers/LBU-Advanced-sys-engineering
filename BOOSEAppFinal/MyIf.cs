using BOOSE;

namespace BOOSEAppFinal
{
    public class MyIf : Command
    {
        private string condition = "";

        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
            condition = (paramList ?? "").Trim();

            if (string.IsNullOrWhiteSpace(condition))
                throw new CommandException("If requires a condition.");
        }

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
                else if (typeName == nameof(MyEnd))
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

            throw new CommandException("Invalid if condition.");
        }

        public override void CheckParameters(string[] parameter)
        {
        }
    }
}