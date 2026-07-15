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
        /// Initializes a new instance of the <see cref="MyParser"/> class with the specified command factory and stored program.
        /// </summary>
        /// <param name="factory">The <see cref="AppCommandFactory"/> used to create command objects.</param>
        /// <param name="program">The <see cref="MyStoredProgram"/> instance to store compiled commands.</param>
        public MyParser(AppCommandFactory factory, MyStoredProgram program)
        {
            _factory = factory;
            _program = program;
        }

        /// <summary>
        /// Parses the provided program text, line by line, creating and compiling command objects
        /// and storing them in the associated <see cref="MyStoredProgram"/> instance.
        /// </summary>
        /// <param name="programText">The program text to parse and compile.</param>
        public void ParseProgram(string programText)
        {
            if (programText == null) programText = string.Empty;

            programText = programText.TrimStart('\uFEFF');

            string[] lines = programText
                .Replace("\r", "")
                .Split('\n', StringSplitOptions.None);

            for (int i = 0; i < lines.Length; i++)
            {
                string raw = lines[i];
                string line = raw.Trim();

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                if (line.Length > 0 && line[0] == '\uFEFF')
                    line = line.Substring(1).TrimStart();

                if (line.StartsWith("*"))
                    continue;

                // Handle FOR block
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
            // Assignment?
            if (IsAssignment(line))
            {
                var assign = new MyAssign();
                assign.Set(_program, line);
                assign.Compile();
                _program.Add(assign);
                return;
            }

            string[] tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string first = tokens[0].ToLower();

            // -----------------------------
            // HANDLE MULTI-WORD END COMMANDS
            // -----------------------------
            if (first == "end" && tokens.Length > 1)
            {
                string second = tokens[1].ToLower();

                if (second == "if")
                {
                    ICommand cmd = _factory.MakeCommand("end if");
                    cmd.Set(_program, "");
                    cmd.Compile();
                    _program.Add(cmd);
                    return;
                }

                if (second == "while")
                {
                    ICommand cmd = _factory.MakeCommand("end while");
                    cmd.Set(_program, "");
                    cmd.Compile();
                    _program.Add(cmd);
                    return;
                }

                if (second == "for")
                {
                    // FOR handled earlier, but safe fallback
                    ICommand cmd = _factory.MakeCommand("end for");
                    cmd.Set(_program, "");
                    cmd.Compile();
                    _program.Add(cmd);
                    return;
                }
            }

            // -----------------------------
            // NORMAL SINGLE-WORD COMMANDS
            // -----------------------------
            string paramText = line.Length > first.Length
                ? line.Substring(first.Length).Trim()
                : string.Empty;

            ICommand normal = _factory.MakeCommand(first);

            if (normal == null)
                throw new Exception($"Unknown command: {first}");

            normal.Set(_program, paramText);
            normal.Compile();
            _program.Add(normal);
        }

        private bool IsAssignment(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return false;

            line = line.Trim().ToLower();

            if (line.StartsWith("int ")) return false;
            if (line.StartsWith("real ")) return false;
            if (line.StartsWith("boolean ")) return false;
            if (line.StartsWith("array ")) return false;
            if (line.StartsWith("if ")) return false;
            if (line.StartsWith("while ")) return false;
            if (line.StartsWith("for ")) return false;
            if (line.StartsWith("method ")) return false;
            if (line.StartsWith("call ")) return false;
            if (line.StartsWith("peek ")) return false;
            if (line.StartsWith("poke ")) return false;

            return line.Contains("=");
        }
    }
}
