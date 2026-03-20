using BOOSE;
using System.Globalization;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Declares a real (double) variable, optionally with an initial value.
    /// Supports: real x   and   real x = 1.25
    /// </summary>
    public class MyReal : Command
    {
        private string _name = string.Empty;
        private double _value = 0.0;
        private bool _hasInitialValue = false;

        /// <summary>
        /// BOOSE calls Set() to attach the program and pass the parameter string.
        /// We parse the declaration here.
        /// </summary>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            // paramList expected: "x" or "x = 1.25"
            var parts = (paramList ?? string.Empty)
                .Split(' ', System.StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 1)
                throw new CommandException("Usage: real x  or  real x = 1.25");

            _name = parts[0];

            _hasInitialValue = false;
            _value = 0.0;

            if (parts.Length == 1)
                return;

            if (parts.Length == 3 && parts[1] == "=")
            {
                // Use invariant parsing so 1.25 always works regardless of UK locale settings
                if (!double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out _value))
                    throw new CommandException("Initial value must be a real number (example: 1.25).");

                _hasInitialValue = true;
                return;
            }

            throw new CommandException("Usage: real x  or  real x = 1.25");
        }

        /// <summary>
        /// Executes the real declaration by creating the variable in the program.
        /// </summary>
        public override void Execute()
        {
            if (Program == null)
                throw new StoredProgramException("No program context available for real declaration.");

            if (string.IsNullOrWhiteSpace(_name))
                throw new CommandException("Variable name cannot be empty.");

            if (Program.VariableExists(_name))
                throw new StoredProgramException($"Variable '{_name}' already exists.");

            var variable = new Evaluation
            {
                VarName = _name,
                Value = 0
            };

            Program.AddVariable(variable);

            if (_hasInitialValue)
            {
                Program.UpdateVariable(_name, _value);
                MyVariables.Set(_name, _value);
            }
            else
            {
                MyVariables.Set(_name, 0);
            }
        }

        Program.AddVariable(variable);

            if (_hasInitialValue)
            {
                // If your BOOSE Evaluation/UpdateVariable only supports int,
                // tell me and we'll switch to the correct type/storage method in your DLL.
                Program.UpdateVariable(_name, _value);
            }
        }

        /// <summary>
        /// Parameter checking is handled in Set() for this command.
        /// </summary>
        public override void CheckParameters(string[] parameter)
        {
            // Intentionally empty
        }
    }
}