using BOOSE;
using System;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Reads and outputs a value from an array at a specified index.
    /// 
    /// BOOSE syntax:
    ///     peek arrayName index
    /// 
    /// Example:
    ///     peek nums 3
    /// 
    /// This command replaces the BOOSE Peek command but without the
    /// restrictions found in the original BOOSE DLL.
    /// </summary>
    public class MyPeek : MyCommand
    {
        private string arrayName = string.Empty;
        private int index;

        /// <summary>
        /// Parses the parameters for the peek command.
        /// Expected input:
        ///     ["arrayName", "index"]
        /// </summary>
        public override void CheckParameters(string[] parameters)
        {
            if (parameters.Length != 2)
                throw new CommandException("Usage: peek arrayName index");

            arrayName = parameters[0];

            if (!int.TryParse(parameters[1], out index))
                throw new CommandException("Array index must be an integer.");
        }

        /// <summary>
        /// Executes the peek command:
        /// Reads array[index] and sends it to the program's output.
        /// </summary>
        public override void Execute()
        {
            if (!CanRun)
                return;

            // Retrieve variable
            var variable = Program.GetVariable(arrayName);

            if (variable is not MyArray arr)
                throw new CommandException($"'{arrayName}' is not an array.");

            // Read value from array
            double value = arr.Get(index);

            // Output it - depending on your program's output system
            Program.Output(value.ToString());
        }
    }
}
