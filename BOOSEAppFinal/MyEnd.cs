using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents the end of a while loop in the BOOSE program.
    /// Handles control flow for exiting or repeating a loop based on the condition.
    /// </summary>
    public class MyEnd : Command
    {
        /// <inheritdoc />
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
        }

        /// <inheritdoc />
        public override void Execute()
        {
            if (Program is not MyStoredProgram p)
                return;

            int current = p.PC;
            int depth = 0;

            // Walk backwards to find the matching MyWhile
            for (int i = current - 1; i >= 0; i--)
            {
                string typeName = p.Commands[i].GetType().Name;

                if (typeName == nameof(MyEnd))
                {
                    depth++;
                }
                else if (typeName == nameof(MyWhile))
                {
                    if (depth == 0)
                    {
                        if (p.Commands[i] is MyWhile w)
                        {
                            // If while condition still true, jump back into the loop body
                            if (w.EvaluateCondition())
                            {
                                p.Jump(i + 1);
                                return;
                            }

                            // Otherwise, continue after this end
                            return;
                        }

                        return;
                    }

                    depth--;
                }
            }
        }

        /// <inheritdoc />
        public override void CheckParameters(string[] parameter)
        {
        }
    }
}