using BOOSE;
using System;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Writes a value into a specific element of an array variable.
    /// 
    /// BOOSE syntax:
    ///     poke arrayName index value
    /// 
    /// Example:
    ///     poke nums 3 99
    /// 
    /// This command replaces the BOOSE Poke class but without the
    /// original BOOSE DLL restrictions.
    /// </summary>
    public class MyPoke : MyCommand
    {
        private string arrayName = string.Empty;
        private int index;
        private double newValue;

        /// <summary>
        /// Parses parameters:
        ///     poke nums 3 99
        /// which become ["nums", "3", "99"].
        /// </summary>
        public override void CheckParameters(string[] parameters)
        {
            if (parameters.Length != 3)
                throw new CommandException("Usage: poke arrayName index value");

            arrayName = parameters[0];

            if (!int.TryParse(parameters[1], out index))
                throw new CommandException("Array index must be an integer.");

            if (!double.TryParse(parameters[2], out newValue))
                throw new CommandException("Array value must be numeric.");
        }

        /// <summary>
        /// Executes the poke operation: array[index] = value.
        /// Validates the array type and index existence.
        /// </summary>
        public override void Execute()
        {
            if (!CanRun)
                return;

            // Find the variable from the stored program.
            var variable = Program.GetVariable(arrayName);

            if (variable is not MyArray arr)
                throw new CommandException($"'{arrayName}' is not an array.");

            // Perform the write
            arr.Set(index, newValue);
        }
    }
}
