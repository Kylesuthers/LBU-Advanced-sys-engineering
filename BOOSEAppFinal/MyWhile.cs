using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents the <c>while</c> command and controls loop execution.
    /// </summary>
    public class MyWhile : Command
    {
        private string condition = "";

        /// <summary>
        /// Sets the loop condition for the <c>while</c> command.
        /// </summary>
        /// <param name="program">The stored program that owns this command.</param>
        /// <param name="paramList">The condition text supplied to the command.</param>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
            condition = (paramList ?? "").Trim();

            if (string.IsNullOrWhiteSpace(condition))
                throw new CommandException("While requires a condition.");
        }

        /// <summary>
        /// Executes the <c>while</c> command and either enters the loop or jumps past it.
        /// </summary>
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

        /// <summary>
        /// Evaluates the condition used by the <c>while</c> command.
        /// </summary>
        /// <param name="text">The condition text to evaluate.</param>
        /// <returns><see langword="true"/> if the condition is satisfied; otherwise <see langword="false"/>.</returns>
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

        /// <summary>
        /// Validates the command parameters for the <c>while</c> command.
        /// </summary>
        /// <param name="parameter">The parameter list to validate.</param>
        public override void CheckParameters(string[] parameter) { }
    }
}
