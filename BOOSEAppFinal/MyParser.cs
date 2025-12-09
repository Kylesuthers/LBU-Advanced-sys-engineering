using System;
using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Custom BOOSE parser for Part 2.
    /// Extends BOOSE.Parser but removes restrictions and adds support for
    /// natural assignment syntax (e.g. "x = 5 + y") using MyAssign.
    /// </summary>
    public class MyParser : Parser
    {
        private readonly MyStoredProgram _myProgram;
        private readonly CommandFactory _factory;

        /// <summary>
        /// Creates a new parser using your custom stored program
        /// and your custom command factory.
        /// </summary>
        public MyParser(CommandFactory factory, MyStoredProgram myProgram)
            : base(factory, myProgram)
        {
            _factory = factory;
            _myProgram = myProgram;
        }

        /// <summary>
        /// Parses a multi-line BOOSE program without BOOSE restrictions.
        /// </summary>
        public override void ParseProgram(string programText)
        {
            string[] lines = programText.Split('\n');

            foreach (var raw in lines)
            {
                string line = raw.Trim();
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                ParseCommand(line);
            }
        }

        /// <summary>
        /// Intercepts assignment ("x = 5") and handles it with MyAssign.
        /// All other commands go to the base parser.
        /// </summary>
        public override ICommand ParseCommand(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return null;

            line = line.Trim();

            // Ignore BOOSE comments
            if (line.StartsWith("*"))
                return null;

            //-------------------------------------------------------
            // DETECT ASSIGNMENT STATEMENT
            //-------------------------------------------------------
            if (IsAssignment(line))
            {
                // Create MyAssign
                var assign = new MyAssign();

                // The parameter list for a command is everything after the command word.
                // But here we pass the whole line (e.g. "x = 5 + y").
                assign.Set(_myProgram, line);
                assign.Compile();

                _myProgram.Add(assign);
                return assign;
            }

            //-------------------------------------------------------
            // FALL BACK TO BOOSE PARSER FOR ALL OTHER COMMANDS
            //-------------------------------------------------------
            return base.ParseCommand(line);
        }

        /// <summary>
        /// Detects whether a line is a standalone assignment (e.g. "x = y + 2"),
        /// but NOT a declaration like "int x = 4".
        /// </summary>
        private bool IsAssignment(string line)
        {
            if (!line.Contains("="))
                return false;

            // First token (command keyword or variable name)
            string[] tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string first = tokens[0].ToLower();

            // If the line begins with int/real/bool/etc → NOT an assignment, it's a declaration
            if (first == "int" || first == "real" ||
                first == "boolean" || first == "bool" ||
                first == "array")
                return false;

            // Otherwise treat it as assignment
            return true;
        }
    }
}
