using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Minimal implementation for a "call" command.
    /// Kept intentionally small so the factory can instantiate it.
    /// Extend later to actually locate and invoke named methods.
    /// </summary>
    public class MyCall : Command
    {
        // Renamed from 'paramList' to 'callText' to address ENC0020 diagnostic.
        private string callText = "";

        /// <summary>
        /// Sets the program context and parameters for this call command.
        /// </summary>
        /// <param name="program">The <see cref="StoredProgram"/> instance to associate with this command.</param>
        /// <param name="paramList">A string containing the parameters for the call command.</param>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
            this.callText = (paramList ?? "").Trim();
        }

        /// <summary>
        /// Executes the call command. Extend this method to implement the logic for invoking named methods.
        /// </summary>
        public override void Execute()
        {

        }

        /// <summary>
        /// Validates the parameters for the call command.
        /// </summary>
        /// <param name="parameter">An array of parameters to validate.</param>
        public override void CheckParameters(string[] parameter)
        {
            // Add parameter validation when implementing call semantics.
        }
    }
}
