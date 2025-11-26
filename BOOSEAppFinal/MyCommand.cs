using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Base class for all custom BOOSE commands.
    /// </summary>
    public abstract class MyCommand : Command
    {
        /// <summary>
        /// Returns true when the command may execute.
        /// </summary>
        public bool CanRun => !MyFlow.Skip;
    }
}
