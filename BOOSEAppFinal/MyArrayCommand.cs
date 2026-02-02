using System;
using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents a command to declare and manage an array variable within the BOOSE application.
    /// </summary>
    public class MyArrayCommand : MyCommand
    {
        private string varName = string.Empty;
        private int size;

        /// <summary>
        /// Checks the parameters for the array command.
        /// </summary>
        /// <param name="parameters">The parameters to check, expected: [type] [name] [size].</param>
        /// <exception cref="CommandException">Thrown if the parameters are invalid.</exception>
        public override void CheckParameters(string[] parameters)
        {
            // Expected: [type] [name] [size]
            // e.g. array int nums 10
            if (parameters.Length < 3)
                throw new CommandException("Usage: array <type> <name> <size>");

            // parameters[0] is type (int/real) - we accept it but we store as double[] anyway
            varName = parameters[1];

            // size may be "10" or "10,2" - take first part
            string rawSize = parameters[2];
            string firstPart = rawSize.Split(',')[0];

            if (!int.TryParse(firstPart, out size) || size < 1)
                throw new CommandException("Array size must be a positive integer.");
        }

        /// <summary>
        /// Executes the array command, adding or updating an array variable in the program.
        /// </summary>
        public override void Execute()
        {
            if (!CanRun)
                return;

            Program.AddOrUpdateVariable(new MyArray(varName, size));
        }
    }
}
