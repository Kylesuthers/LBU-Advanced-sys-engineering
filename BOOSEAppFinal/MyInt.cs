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

            string text = (paramList ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(text))
                throw new CommandException("Usage: int x  or  int x = 5");

            if (!text.Contains("="))
            {
                _name = text;
                _hasInitialValue = false;
                _value = 0;
                return;
            }

            string[] parts = text.Split('=');

            if (parts.Length != 2)
                throw new CommandException("Usage: int x  or  int x = 5");

            _name = parts[0].Trim();

            if (string.IsNullOrWhiteSpace(_name))
                throw new CommandException("Variable name cannot be empty.");

            if (!int.TryParse(parts[1].Trim(), out _value))
                throw new CommandException("Initial value must be a whole number.");

            _hasInitialValue = true;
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
        /// Checks the parameters for the command. This method is handled in Set().
        /// </summary>
        /// <param name="parameter">The parameters to check.</param>
        public override void CheckParameters(string[] parameter)
        {
            // handled in Set()
        }
    }
}