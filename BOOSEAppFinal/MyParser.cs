using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Provides parsing functionality for BOOSE programs, allowing commands to be parsed
    /// and added to a stored program without enforcing BOOSE-specific limits.
    /// </summary>
    public class MyParser : Parser
    {
        /// <summary>
        /// Initialises a new instance of the <see cref="MyParser"/> class,
        /// linking it to the chosen command factory and stored program.
        /// </summary>
        /// <param name="factory">The factory responsible for creating command objects.</param>
        /// <param name="program">The stored program where each parsed command is added.</param>
        public MyParser(CommandFactory factory, StoredProgram program)
            : base(factory, program)
        {
        }

        /// <summary>
        /// Parses a BOOSE program without applying the BOOSE
        /// limits on things like line count and variable usage (eg. number of used integers).
        /// </summary>
        public override void ParseProgram(string program)
        {
            string[] lines = program.Split('\n');

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                ParseCommand(line.Trim());
            }
        }
    }
}

