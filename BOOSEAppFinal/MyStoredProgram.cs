using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using BOOSE;

namespace BOOSEAppFinal
{

    /// https://thunderous-torrone-b5cc9b.netlify.app/
    /// <summary>
    /// Represents a stored program containing commands, variables, methods, and output management for execution.
    /// </summary>
    public partial class MyStoredProgram : StoredProgram
    {
        /// <summary>
        /// Stores custom methods by name.
        /// </summary>
        public Dictionary<string, MyMethod> methods = new Dictionary<string, MyMethod>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MyStoredProgram"/> class with the specified canvas.
        /// </summary>
        /// <param name="canvas">The canvas to be used by the stored program.</param>
        public MyStoredProgram(ICanvas canvas) : base(canvas)
        {
        }

        private readonly List<ICommand> _commands = new();

        /// <summary>
        /// Gets the current program counter.
        /// </summary>
        public int PC { get; private set; } = 0;

        /// <summary>
        /// Gets a read-only view of stored commands.
        /// </summary>
        public IReadOnlyList<ICommand> Commands => _commands;

        /// <summary>
        /// Clears commands, variables, methods, and output ready for a fresh run.
        /// </summary>
        public void ClearAll()
        {
            _commands.Clear();
            methods.Clear();
            PC = 0;
            ClearVariables();
            ClearOutput();
            ArrayStore.Instance.Clear();
        }

        /// <summary>
        /// Adds a command to the stored program.
        /// </summary>
        /// <param name="cmd">The command to add.</param>
        public void Add(ICommand cmd)
        {
            if (cmd != null)
                _commands.Add(cmd);
        }

        /// <summary>
        /// Jumps execution to a specific command index.
        /// </summary>
        /// <param name="targetIndex">The index to jump to.</param>
        public void Jump(int targetIndex)
        {
            if (targetIndex < 0) targetIndex = 0;
            if (targetIndex > _commands.Count) targetIndex = _commands.Count;
            PC = targetIndex;
        }

        /// <summary>
        /// Runs the stored program from the current program counter.
        /// </summary>
        public void Run()
        {
            while (PC < _commands.Count)
            {
                int before = PC;
                _commands[PC].Execute();

                if (PC == before)
                    PC++;
            }
        }

        private readonly List<string> _output = new();

        /// <summary>
        /// Adds a message to the output log.
        /// </summary>
        /// <param name="message">The message to add.</param>
        public void Output(string message)
        {
            _output.Add(message ?? string.Empty);
        }

        /// <summary>
        /// Clears the output log.
        /// </summary>
        public void ClearOutput()
        {
            _output.Clear();
        }

        /// <summary>
        /// Gets all output as one string.
        /// </summary>
        /// <returns>The output log text.</returns>
        public string GetOutputText()
        {
            return string.Join(Environment.NewLine, _output);
        }

        private readonly ArrayList variables = new ArrayList();

        /// <summary>
        /// Checks whether a variable with the given name exists.
        /// </summary>
        /// <param name="name">The variable name.</param>
        /// <returns>True if found; otherwise false.</returns>
        public new bool VariableExists(string name)
        {
            foreach (var v in variables)
            {
                if (v is MyVariable mv &&
                    mv.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Gets a variable by name.
        /// </summary>
        /// <param name="name">The variable name.</param>
        /// <returns>The matching variable.</returns>
        /// <exception cref="Exception">Thrown if the variable does not exist.</exception>
        public new MyVariable GetVariable(string name)
        {
            foreach (var v in variables)
            {
                if (v is MyVariable mv &&
                    mv.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return mv;
            }

            throw new Exception($"Variable '{name}' does not exist.");
        }

        /// <summary>
        /// Adds a variable or updates an existing one.
        /// </summary>
        /// <param name="variable">The variable to add or update.</param>
        public void AddOrUpdateVariable(MyVariable variable)
        {
            for (int i = 0; i < variables.Count; i++)
            {
                if (variables[i] is MyVariable mv &&
                    mv.Name.Equals(variable.Name, StringComparison.OrdinalIgnoreCase))
                {
                    variables[i] = variable;
                    return;
                }
            }

            variables.Add(variable);
        }

        /// <summary>
        /// Clears all stored variables.
        /// </summary>
        public void ClearVariables()
        {
            variables.Clear();
        }

        /// <summary>
        /// Gets a formatted list of all stored variables.
        /// </summary>
        /// <returns>A formatted variable dump.</returns>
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