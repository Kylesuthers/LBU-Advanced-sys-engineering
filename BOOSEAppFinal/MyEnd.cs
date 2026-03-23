using BOOSE;
using System.Diagnostics;

namespace BOOSEAppFinal
{
    public class MyEnd : Command
    {
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, "");   // Force NO parameters
        }

        public override void Execute()
        {
            if (Program is not MyStoredProgram p)
                throw new StoredProgramException("MyEnd requires MyStoredProgram.");

            int depth = 0;

            // Search backwards for matching WHILE
            for (int i = p.PC - 1; i >= 0; i--)
            {
                string type = p.Commands[i].GetType().Name;

                if (type == nameof(MyEnd))
                    depth++;

                else if (type == nameof(MyWhile))
                {
                    if (depth == 0)
                    {
                        p.Jump(i);   // Jump back to WHILE
                        return;
                    }
                    depth--;
                }
            }

            // If no matching WHILE found → just continue
        }

        public override void CheckParameters(string[] parameter)
        {
            // MyEnd never takes parameters — ignore anything passed
        }
    }
}
