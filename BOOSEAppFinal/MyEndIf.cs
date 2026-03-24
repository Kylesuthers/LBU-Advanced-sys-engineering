using BOOSE;
using System.Diagnostics;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents the MyEndIf command, which marks the end of a conditional block in a stored program.
    /// </summary>
    public class MyEndIf : Command
    {
        /// <summary>
        /// Sets the program and parameter list for the MyEndIf command.
        /// </summary>
        /// <param name="program">The stored program to associate with this command.</param>
        /// <param name="paramList">The parameter list for the command (not used for MyEndIf).</param>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, string.Empty);
        }

        /// <summary>
        /// Executes the MyEndIf command.
        /// </summary>
        public override void Execute()
        {
            Debug.WriteLine("MyEndIf executed");
        }

        /// <summary>
        /// Checks the parameters for the MyEndIf command.
        /// </summary>
        /// <param name="parameter">The parameters to check.</param>
        public override void CheckParameters(string[] parameter)
        {
        }
    }
}