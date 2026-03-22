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
        /// Parses the provided program text, line by line, creating and compiling command objects,
        /// and storing them in the associated <see cref="MyStoredProgram"/>.
        /// </summary>
        /// <param name="programText">The program text to parse and load into the program.</param>
        public void ParseProgram(string programText)
        {
            if (programText == null) programText = string.Empty;

            // remove BOM if present at start of text
            programText = programText.TrimStart('\uFEFF');

            string[] lines = programText
                .Replace("\r", "")
                .Split('\n', StringSplitOptions.None);

            // use for loop so we can skip ahead (needed for blocks like "for ... end for")
            for (int i = 0; i < lines.Length; i++)
            {
                string raw = lines[i];
                string line = raw.Trim();

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // remove stray BOM characters inside lines
                if (line.Length > 0 && line[0] == '\uFEFF')
                    line = line.Substring(1).TrimStart();

                if (line.StartsWith("*"))
                    continue;

                // Handle FOR block (collect lines until "end for")
                if (line.StartsWith("for", StringComparison.OrdinalIgnoreCase))
                {
                    var loop = new MyFor();

                    string paramText = line.Length > 3
                        ? line.Substring(3).Trim()
                        : string.Empty;

                    loop.Set(_program, paramText);

                    while (++i < lines.Length)
                    {
                        string body = lines[i].Trim();

                        if (string.IsNullOrWhiteSpace(body))
                            continue;

                        if (body.StartsWith("*"))
                            continue;

                        if (body.Equals("end for", StringComparison.OrdinalIgnoreCase))
                            break;

                        loop.AddBodyLine(body);
                    }

                    loop.Compile();
                    _program.Add(loop);
                    continue;
                }

                ParseAndAddCommand(line);
            }
        }

        private void ParseAndAddCommand(string line)
        {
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

            if (line.StartsWith("int "))
                return false;

            if (line.StartsWith("real "))
                return false;

            if (line.StartsWith("boolean "))
                return false;

            if (line.StartsWith("array "))
                return false;

            if (line.StartsWith("if "))
                return false;

            if (line.StartsWith("while "))
                return false;

            if (line.StartsWith("for "))
                return false;

            if (line.StartsWith("method "))
                return false;

            if (line.StartsWith("call "))
                return false;

            return line.Contains("=");
        }
    }
}