using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Base class for all custom BOOSE commands.
    /// Flow control support only. Canvas is inherited
    /// from BOOSE.Command via ICommand.
    /// </summary>
    public abstract class MyCommand : Command
    {
        /// <summary>
        /// Returns true when the command may execute
        /// depending on flow control (IF/WHILE).
        /// </summary>
        public bool CanRun => !MyFlow.Skip;
    }
}
