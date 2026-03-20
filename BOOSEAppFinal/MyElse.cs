using BOOSE;

namespace BOOSEAppFinal
{
    public class MyElse : Command
    {
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
        }

        public override void Execute()
        {
            if (Program is not MyStoredProgram p)
                throw new StoredProgramException("MyElse requires MyStoredProgram.");

            int current = p.PC;
            int depth = 0;

            for (int i = current + 1; i < p.Commands.Count; i++)
            {
                string typeName = p.Commands[i].GetType().Name;

                if (typeName == nameof(MyIf))
                    depth++;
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

            throw new StoredProgramException("Else without matching end if.");
        }

        public override void CheckParameters(string[] parameter)
        {
        }
    }
}