using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Base class for all custom BOOSE commands.
    /// Adds flow-control support and exposes the custom
    /// <see cref="MyStoredProgram"/> instance.
    /// </summary>
    public abstract class MyCommand : Command
    {
        /// <summary>
        /// Gives derived commands access to the custom MyStoredProgram.
        /// This hides the BOOSE StoredProgram reference intentionally.
        /// </summary>
        public new MyStoredProgram Program { get; set; }

        /// <summary>
        /// Returns true when flow control allows command execution.
        /// If MyFlow.Skip is true, commands inside a false IF/WHILE do not execute.
        /// </summary>
        public bool CanRun => !MyFlow.Skip;
    }
}
