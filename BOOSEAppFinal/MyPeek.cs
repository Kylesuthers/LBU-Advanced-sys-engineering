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
            dynamic array = GetArraySafe(arrayName);

            Debug.WriteLine($"[MyPeek.Execute] targetVar='{targetVar}', arrayName='{arrayName}', index={index}, IsReal={array.IsReal}");

            if (array.IsReal)
            {
                // REAL array → store DOUBLE
                double value = array.GetDouble(index);
                Debug.WriteLine($"[MyPeek.Execute] read real value={value}");

                StoreReal(targetVar, value);
            }
            else
            {
                // INT array → store INT
                int value = (int)array.GetDouble(index);
                Debug.WriteLine($"[MyPeek.Execute] read int value={value}");

                StoreInt(targetVar, value);
            }
        }

        private int GetInt(string token)
        {
            if (int.TryParse(token, out var n)) return n;
            if (!Program.VariableExists(token)) throw new StoredProgramException($"Variable '{token}' does not exist.");
            return System.Convert.ToInt32(Program.GetVariable(token).Value);
        }

        /// <summary>
        /// Stores a double value in the specified variable.
        /// </summary>
        /// <param name="varName">The variable name.</param>
        /// <param name="value">The double value to store.</param>
        private void StoreReal(string varName, double value)
        {
            MyVariables.Set(varName, value);
        }

        /// <summary>
        /// Stores an int value in the specified variable.
        /// </summary>
        /// <param name="varName">The variable name.</param>
        /// <param name="value">The int value to store.</param>
        private void StoreInt(string varName, int value)
        {
            if (Program.VariableExists(varName))
            {
                Program.UpdateVariable(varName, value);
            }
            else
            {
                Program.AddVariable(new Evaluation { VarName = varName, Value = value });
            }

            MyVariables.Set(varName, value);
        }

        /// <summary>
        /// Checks the parameters for the MyPeek command.
        /// This method is required by the ICommand interface but is not used in this implementation.
        /// </summary>
        /// <param name="parameter">The array of parameters to check.</param>
        public override void CheckParameters(string[] parameter) { }

        /// <summary>
        /// Safely retrieves an array by name from the program.
        /// Throws an exception if the array does not exist.
        /// </summary>
        /// <param name="arrayName">The name of the array to retrieve.</param>
        /// <returns>The array object.</returns>
        private dynamic GetArraySafe(string arrayName)
        {
            try
            {
                return ArrayStore.Instance.Get(arrayName);
            }
            catch (System.Collections.Generic.KeyNotFoundException)
            {
                throw new StoredProgramException($"Array '{arrayName}' does not exist.");
            }
        }

        private static string NormalizeArrayName(string name)
        {
            return name.Equals("log", System.StringComparison.OrdinalIgnoreCase)
                ? "logs"
                : name;
        }
    }
}