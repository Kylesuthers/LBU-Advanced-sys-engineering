using BOOSE;

namespace BOOSEAppFinal
{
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

            // If TRUE → run loop body normally
            // MyEnd will jump back here after the body executes
            if (result)
                return;

            // If FALSE → skip to matching END
            int depth = 0;

            for (int i = p.PC + 1; i < p.Commands.Count; i++)
            {
                var cmd = p.Commands[i];
                string type = cmd.GetType().Name;

                if (type == nameof(MyWhile))
                    depth++;

                else if (type == nameof(MyEnd))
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
            string[] ops = { "<=", ">=", "==", "!=", "<", ">" };

            foreach (string op in ops)
            {
                int idx = text.IndexOf(op);
                if (idx > -1)
                {
                    string left = text[..idx].Trim();
                    string right = text[(idx + op.Length)..].Trim();

                    double L = MyExpressions.Evaluate(left, Program as MyStoredProgram);
                    double R = MyExpressions.Evaluate(right, Program as MyStoredProgram);


                    return op switch
                    {
                        "<" => L < R,
                        ">" => L > R,
                        "<=" => L <= R,
                        ">=" => L >= R,
                        "==" => L == R,
                        "!=" => L != R,
                        _ => false
                    };
                }
            }

            throw new CommandException("Invalid while condition.");
        }

        public override void CheckParameters(string[] parameter) { }
    }
}
