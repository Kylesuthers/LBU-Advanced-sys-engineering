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

        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
            this.paramList = (paramList ?? "").Trim();
        }

        public override void Execute()
        {
            // No runtime behaviour yet; useful to keep compile-time references valid.
            System.Diagnostics.Debug.WriteLine($"MyCast.Execute() invoked with: {paramList}");
        }

        public override void CheckParameters(string[] parameter)
        {
            // No checks yet.
        }
    }
}
