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

        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
            this.callText = (paramList ?? "").Trim();
        }

        public override void Execute()
        {
            // No-op for now. Replace with method lookup/invocation when ready.
            System.Diagnostics.Debug.WriteLine($"MyCall.Execute() invoked with: {callText}");
        }

        public override void CheckParameters(string[] parameter)
        {
            // Add parameter validation when implementing call semantics.
        }
    }
}
