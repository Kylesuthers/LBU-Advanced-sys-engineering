using System;
using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Custom parser.
    /// Reads program text line-by-line, creates command objects via AppCommandFactory,
    /// compiles them, and stores them in MyStoredProgram.
    /// </summary>
    public class MyParser
    {
        private readonly AppCommandFactory _factory;
        private readonly MyStoredProgram _program;

        /// <summary>
        /// Initializes a new instance of the <see cref="MyParser"/> class.
        /// </summary>
        /// <param name="factory">The command factory to use for creating commands.</param>
        /// <param name="program">The program storage to load commands into.</param>
        public MyParser(AppCommandFactory factory, MyStoredProgram program)
        {
            _factory = factory;
            _program = program;
        }

        /// <summary>
        /// Parses and loads a multi-line BOOSE program into MyStoredProgram.
        /// </summary>
        public void ParseProgram(string programText)
        {
            if (programText == null) programText = string.Empty;

            // remove BOM if present at start of text
            programText = programText.TrimStart('\uFEFF');

            string[] lines = programText
                .Replace("\r", "")
                .Split('\n', StringSplitOptions.None);

            foreach (string raw in lines)
            {
                string line = raw.Trim();

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // remove any stray BOM or invisible unicode at start of a pasted line
                if (line.Length > 0 && line[0] == '\uFEFF')
                    line = line.Substring(1).TrimStart();

                // BOOSE comments start with *
                if (line.StartsWith("*"))
                    continue;

                ParseAndAddCommand(line);
            }
        }

        private void ParseAndAddCommand(string line)
        {
            // Assignment interception (your unrestricted syntax)
            if (IsAssignment(line))
            {
                var assign = new MyAssign();
                assign.Set(_program, line);
                assign.Compile();
                _program.Add(assign);
                return;
            }

            string[] tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string commandWord = tokens[0];

            string paramText = line.Length > commandWord.Length
                ? line.Substring(commandWord.Length).Trim()
                : string.Empty;

            ICommand cmd = _factory.MakeCommand(commandWord);

            if (cmd == null)
                throw new Exception($"Unknown command: {commandWord}");

            cmd.Set(_program, paramText);
            cmd.Compile();

            _program.Add(cmd);
        }

        private bool IsAssignment(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return false;

            line = line.Trim().ToLower();

            // Declarations are NOT plain assignments
            if (line.StartsWith("int "))
                return false;

            if (line.StartsWith("real "))
                return false;

            if (line.StartsWith("boolean "))
                return false;

            if (line.StartsWith("array "))
                return false;

            // Plain assignment must contain '='
            return line.Contains("=");
        }
    }
}
