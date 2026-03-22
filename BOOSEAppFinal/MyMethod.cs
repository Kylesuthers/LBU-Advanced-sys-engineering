using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Minimal implementation for a "method" declaration command.
    /// Declaration semantics should be added later (store start/end, parameters, etc.).
    /// </summary>
    public class MyMethod : Command
    {
        private string paramList = "";

        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
            this.paramList = (paramList ?? "").Trim();
        }

        public override void Execute()
        {
            // Method declarations typically don't execute at parse-time in this model.
            System.Diagnostics.Debug.WriteLine($"MyMethod.Execute() declaration: {paramList}");
        }

        public override void CheckParameters(string[] parameter)
        {
            // Validate method signature here when implementing semantics.
        }
    }
}
