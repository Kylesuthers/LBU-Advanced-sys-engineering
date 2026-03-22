using BOOSE;

namespace BOOSEAppFinal
{
    public class MyEnd : Command
    {
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
        }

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

        public override void CheckParameters(string[] parameter)
        {
        }
    }
}