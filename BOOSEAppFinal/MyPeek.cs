using BOOSE;
using System.Diagnostics;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Reads a value from an array into a variable.
    /// Usage: peek varName = arrayName index
    /// </summary>
    public class MyPeek : Command
    {
        private string targetVar = "";
        private string arrayName = "";
        private string indexToken = "";

        /// <summary>
        /// Sets the parameters for the MyPeek command.
        /// Usage: peek varName = arrayName index
        /// </summary>
        /// <param name="program">The stored program instance.</param>
        /// <param name="paramList">The parameter list as a string.</param>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            Debug.WriteLine($"[MyPeek.Set] paramList='{paramList}'");

            var p = (paramList ?? "").Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
            if (p.Length != 4 || p[1] != "=") throw new CommandException("Usage: peek varName = arrayName index");

            targetVar = p[0];
            arrayName = NormalizeArrayName(p[2]);
            indexToken = p[3];

            Debug.WriteLine($"[MyPeek.Set] targetVar='{targetVar}', arrayName='{arrayName}', indexToken='{indexToken}'");
        }

        /// <summary>
        /// Executes the MyPeek command, reading a value from the specified array at the given index
        /// and storing it in the target variable.
        /// </summary>
        public override void Execute()
        {
            int index = GetInt(indexToken);
            var array = ArrayStore.Instance.Get(arrayName);

            Debug.WriteLine($"[MyPeek.Execute] targetVar='{targetVar}', arrayName='{arrayName}', index={index}, IsReal={array.IsReal}");

            // Read numeric value (double) from array (works for int and real arrays)
            double value = array.GetDouble(index);

            Debug.WriteLine($"[MyPeek.Execute] read value={value}");

            // If a stored-program variable already exists, update it there.
            // Store the value in the global variable table so commands such as
            // `circle x` and `write y` can read it without hitting BOOSE type checks.
            MyVariables.Set(targetVar, value);
        }

        private int GetInt(string token)
        {
            if (int.TryParse(token, out var n)) return n;
            if (!Program.VariableExists(token)) throw new StoredProgramException($"Variable '{token}' does not exist.");
            return System.Convert.ToInt32(Program.GetVariable(token).Value);
        }

        private static string NormalizeArrayName(string name)
        {
            return name.Equals("log", System.StringComparison.OrdinalIgnoreCase)
                ? "logs"
                : name;
        }

        /// <summary>
        /// Checks the parameters for the MyPeek command.
        /// This method is required by the ICommand interface but is not used in this implementation.
        /// </summary>
        /// <param name="parameter">The array of parameters to check.</param>
        public override void CheckParameters(string[] parameter) { }
    }
}