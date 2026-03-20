using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Declares an integer variable, optionally with an initial value.
    /// Supports: int x   and   int x = 5
    /// </summary>
    public class MyInt : Command
    {
        private string _name = string.Empty;
        private int _value;
        private bool _hasInitialValue;

        /// <summary>
        /// BOOSE passes parameters through Set(). This parses "x" or "x = 5".
        /// </summary>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            var parts = (paramList ?? string.Empty)
                .Split(' ', System.StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
                throw new CommandException("Usage: int x  or  int x = 5");

            _name = parts[0];
            _hasInitialValue = false;
            _value = 0;

            if (parts.Length == 1)
                return;

            if (parts.Length == 3 && parts[1] == "=")
            {
                if (!int.TryParse(parts[2], out _value))
                    throw new CommandException("Initial value must be a whole number.");

                _hasInitialValue = true;
                return;
            }

            throw new CommandException("Usage: int x  or  int x = 5");
        }

        /// <summary>
        /// Creates the variable in the StoredProgram and sets initial value if provided.
        /// </summary>
        public override void Execute()
        {
            if (Program == null)
                throw new StoredProgramException("No program context available for int.");

            if (string.IsNullOrWhiteSpace(_name))
                throw new CommandException("Variable name cannot be empty.");

            if (Program.VariableExists(_name))
                throw new StoredProgramException($"Variable '{_name}' already exists.");

            Program.AddVariable(new Evaluation { VarName = _name, Value = 0 });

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

        /// <summary>
        /// Parameter checking is handled in Set() for this command.
        /// </summary>
        public override void CheckParameters(string[] parameter)
        {
        }
    }
}