using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Minimal implementation for a "cast" command placeholder.
    /// Implement actual casting semantics later.
    /// </summary>
    public class MyCast : Command
    {
        private string paramList = "";

        /// <summary>
        /// Sets the program and parameter list for the MyCast command.
        /// </summary>
        /// <param name="program">The <see cref="StoredProgram"/> instance to associate with this command.</param>
        /// <param name="paramList">The parameter list as a string.</param>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
            this.paramList = (paramList ?? "").Trim();
        }


        /// <summary>
        /// Executes the MyCast command.
        /// Currently, this method does not perform any runtime behavior.
        /// </summary>
        public override void Execute()
        {

        }

        /// <summary>
        /// Checks the parameters for the MyCast command.
        /// Currently, no parameter validation is implemented.
        /// </summary>
        /// <param name="parameter">The parameters to check.</param>
        public override void CheckParameters(string[] parameter)
        {
            // No checks yet.
        }
    }
}
