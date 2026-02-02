using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using BOOSE;

namespace BOOSEAppFinal
{

    /// <summary>
    /// Represents a stored program containing commands, variables, and output management for execution.
    /// </summary>
    public class MyStoredProgram : StoredProgram


    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MyStoredProgram"/> class with the specified canvas.
        /// </summary>
        /// <param name="canvas">The canvas to be used by the stored program.</param>
        public MyStoredProgram(ICanvas canvas) : base(canvas)
        {
        }

        private readonly List<ICommand> _commands = new();

        /// <summary>Program Counter (current command index)</summary>
        public int PC { get; private set; } = 0;

        /// <summary>Read-only view of commands for Compile-time scanning (IF matching END)</summary>
        public IReadOnlyList<ICommand> Commands => _commands;

        /// <summary>Clears commands, variables and output (fresh run)</summary>
        public void ClearAll()
        {
            _commands.Clear();
            PC = 0;
            ClearVariables();
            ClearOutput();
        }

        /// <summary>Add a command to the program</summary>
        public void Add(ICommand cmd)
        {
            if (cmd == null) return;
            _commands.Add(cmd);
        }

        /// <summary>Jump to a command index (used by IF/ELSE/END)</summary>
        public void Jump(int targetIndex)
        {
            // clamp: jumping past end just ends execution cleanly
            if (targetIndex < 0) targetIndex = 0;
            if (targetIndex > _commands.Count) targetIndex = _commands.Count;

            PC = targetIndex;
        }

        /// <summary>Run the program from the current PC</summary>
        public void Run()
        {
            while (PC < _commands.Count)
            {
                int before = PC;

                // Execute current command
                _commands[PC].Execute();

                // If command didn't move PC itself, advance normally
                if (PC == before)
                    PC++;
            }
        }

        // -------------------------
        // Output capture (for peek/write)
        // -------------------------
        private readonly List<string> _output = new();

        public void Output(string message)
        {
            _output.Add(message ?? string.Empty);
        }

        public void ClearOutput() => _output.Clear();

        public string GetOutputText() => string.Join(Environment.NewLine, _output);

        // -------------------------
        // Variables (unrestricted table)
        // -------------------------
        private readonly ArrayList variables = new ArrayList();

        public bool VariableExists(string name)
        {
            foreach (var v in variables)
            {
                if (v is MyVariable mv &&
                    mv.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        public MyVariable GetVariable(string name)
        {
            foreach (var v in variables)
            {
                if (v is MyVariable mv &&
                    mv.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return mv;
            }

            throw new Exception($"Variable '{name}' does not exist.");
        }

        public void AddOrUpdateVariable(MyVariable variable)
        {
            for (int i = 0; i < variables.Count; i++)
            {
                if (variables[i] is MyVariable mv &&
                    mv.Name.Equals(variable.Name, StringComparison.OrdinalIgnoreCase))
                {
                    variables[i] = variable;   // overwrite existing
                    return;
                }
            }

            variables.Add(variable);
        }

        public void ClearVariables() => variables.Clear();

        public string DumpVariables()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Stored Variables:");

            foreach (var v in variables)
                sb.AppendLine("  " + v);

            return sb.ToString();
        }
    }
}
