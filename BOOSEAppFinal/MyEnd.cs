using BOOSE;
using System.Diagnostics;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents the END command in the BOOSE application, which marks the end of a WHILE loop block.
    /// </summary>
    public class MyEnd : Command
    {
        /// <summary>
        /// Sets the <see cref="MyEnd"/> command for the specified <paramref name="program"/>.
        /// This command does not accept any parameters; any provided parameters are ignored.
        /// </summary>
        /// <param name="program">The program to associate with this command.</param>
        /// <param name="paramList">The parameter list (ignored).</param>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, "");   // Force NO parameters
        }

        /// <summary>
        /// Executes the <see cref="MyEnd"/> command, which searches backwards for a matching <see cref="MyWhile"/> command.
        /// If a matching <see cref="MyWhile"/> is found, the program counter jumps back to it; otherwise, execution continues.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown if the associated program is not a <see cref="MyStoredProgram"/>.</exception>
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

        /// <summary>
        /// Checks the parameters for the <see cref="MyEnd"/> command.
        /// This command never takes parameters, so any passed parameters are ignored.
        /// </summary>
        /// <param name="parameter">The parameters to check (ignored).</param>
        public override void CheckParameters(string[] parameter)
        {
            // MyEnd never takes parameters — ignore anything passed
        }
    }
}
