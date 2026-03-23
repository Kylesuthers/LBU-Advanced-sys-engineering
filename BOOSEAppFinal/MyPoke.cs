using BOOSE;
using System.Globalization;
using System.Diagnostics;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Writes a value into an array.
    /// Usage: poke arrayName index = value
    /// </summary>
    public class MyPoke : Command
    {
        private string arrayName = "";
        private string indexToken = "";
        private string valueToken = "";

        /// <summary>
        /// Sets the parameters for the poke command.
        /// Usage: poke arrayName index = value
        /// </summary>
        /// <param name="program">The stored program context.</param>
        /// <param name="paramList">The parameter list string.</param>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            Debug.WriteLine($"[MyPoke.Set] paramList='{paramList}'");

            var p = paramList.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);

            if (p.Length != 4 || p[2] != "=")
                throw new CommandException("Usage: poke arrayName index = value");

            arrayName = NormalizeArrayName(p[0]);
            indexToken = p[1];
            valueToken = p[3];

            Debug.WriteLine($"[MyPoke.Set] arrayName='{arrayName}', indexToken='{indexToken}', valueToken='{valueToken}'");
        }

        
        /// <summary>
        /// Executes the poke command, writing a value into the specified array at the given index.
        /// </summary>
        public override void Execute()
        {
            int index = GetInt(indexToken);
            double value = GetValue(valueToken);

            var arr = ArrayStore.Instance.Get(arrayName);
            Debug.WriteLine($"[MyPoke.Execute] arrayName='{arrayName}', index={index}, value={value}, IsReal={arr.IsReal}");

            if (arr.IsReal)
            {
                arr.SetDouble(index, value);
            }
            else
            {
                if (value % 1 != 0)
                    throw new CommandException("Integer arrays only accept whole numbers.");

                arr.SetInt(index, (int)value);
            }
        }

        private double GetValue(string token)
        {
            if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double n))
                return n;

            if (!Program.VariableExists(token))
                throw new StoredProgramException($"Variable '{token}' does not exist.");

            return Program.GetVariable(token).Value;
        }

        private int GetInt(string token)
        {
            if (int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n))
                return n;

            if (!Program.VariableExists(token))
                throw new StoredProgramException($"Variable '{token}' does not exist.");

            double value = Program.GetVariable(token).Value;
            if (value % 1 != 0)
                throw new CommandException("Index must be a whole number.");

            return (int)value;
        }

        private static string NormalizeArrayName(string name)
        {
            return name.Equals("log", System.StringComparison.OrdinalIgnoreCase)
                ? "logs"
                : name;
        }

        /// <summary>
        /// Checks the parameters for the poke command.
        /// </summary>
        /// <param name="parameter">The array of parameters to check.</param>
        public override void CheckParameters(string[] parameter) { }
    }
}