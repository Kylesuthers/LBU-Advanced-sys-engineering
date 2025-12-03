using System;
using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Provides parsing functionality for BOOSE programs, allowing commands to be parsed
    /// and added to a stored program without enforcing BOOSE-specific limits.
    /// This parser also supports assignments (width = 2*radius) using MyEval/MyVariables.
    /// </summary>
    public class MyParser : Parser
    {
        // Keep our own reference to the program so we can add commands.
        private readonly StoredProgram _program;

        /// <summary>
        /// Initialises a new instance of the <see cref="MyParser"/> class,
        /// linking it to the chosen command factory and stored program.
        /// </summary>
        /// <param name="factory">The factory responsible for creating command objects.</param>
        /// <param name="program">The stored program where each parsed command is added.</param>
        public MyParser(CommandFactory factory, StoredProgram program)
            : base(factory, program)
        {
            _program = program;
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

                // Use our overridden ParseCommand for each line.
                ParseCommand(line.Trim());
            }
        }

        /// <summary>
        /// Parses a single BOOSE command. 
        /// Intercepts bare assignments (e.g. width = 2*radius) and routes them
        /// through MyEval/MyVariables, while delegating all other commands to
        /// the original BOOSE Parser logic.
        /// </summary>
        public override ICommand ParseCommand(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return null;

            line = line.Trim();

            // Skip comment lines (BOOSE uses '*' at start for comments)
            if (line[0] == '*')
                return null;

            // Split once to inspect the first word (command or variable name)
            string[] tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string first = tokens[0].ToLowerInvariant();

            // Detect bare assignment (e.g. "width = 2*radius"),
            // but DO NOT treat declarations (int x = 10) as assignments here.
            if (line.Contains('=') &&
                !first.Equals("int", StringComparison.OrdinalIgnoreCase) &&
                !first.Equals("real", StringComparison.OrdinalIgnoreCase) &&
                !first.Equals("bool", StringComparison.OrdinalIgnoreCase) &&
                !first.Equals("boolean", StringComparison.OrdinalIgnoreCase))
            {
                // Use Myevaluator for assignments.
                // The whole line (e.g. "width = 2*radius") is passed as the parameter text.
                var eval = new MyEval();

                // Set the stored program so the command is properly initialised.
                // The second argument is the raw text used by Command.Compile/CheckParameters.
                eval.Set(_program, line);

                // Let the command parse its own parameters.
                eval.Compile();

                // Add the command to the stored program.
                _program.Add(eval);

                return eval;
            }

            // For non-assignment commands, fall back to the original BOOSE parser logic.
            // This will:
            //  - normalise the line (뻨)
            //  - choose the proper command via the factory
            //  - call Set(program, parameters) and Compile()
            return base.ParseCommand(line);
        }
    }
}
