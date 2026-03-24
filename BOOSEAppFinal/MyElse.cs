using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents the <c>else</c> command and transfers control to the matching <c>end if</c>.
    /// </summary>
    public class MyElse : Command
    {
        /// <summary>
        /// Sets the command parameters for the <c>else</c> command.
        /// </summary>
        /// <param name="program">The stored program that owns this command.</param>
        /// <param name="paramList">The parameter list supplied to the command.</param>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
        }

        /// <summary>
        /// Executes the <c>else</c> command by jumping to the instruction after the matching <c>end if</c>.
        /// </summary>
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
                else if (typeName == nameof(MyEndIf))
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

        /// <summary>
        /// Validates the command parameters for the <c>else</c> command.
        /// </summary>
        /// <param name="parameter">The parameter list to validate.</param>
        public override void CheckParameters(string[] parameter)
        {
        }
    }
}