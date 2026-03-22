using BOOSE;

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

            var p = paramList.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);

            if (p.Length != 4 || p[2] != "=")
                throw new CommandException("Usage: poke arrayName index = value");

            arrayName = p[0];
            indexToken = p[1];
            valueToken = p[3];
        }

        
        /// <summary>
        /// Executes the poke command, writing a value into the specified array at the given index.
        /// </summary>
        public override void Execute()
        {
            int index = GetValue(indexToken);
            int value = GetValue(valueToken);

            var arr = ArrayStore.Instance.Get(arrayName);
            if (arr.IsReal)
            {
                arr.SetDouble(index, value);
            }
            else
            {
                arr.SetInt(index, value);
            }
        }

        private int GetValue(string token)
        {
            if (int.TryParse(token, out int n))
                return n;

            if (!Program.VariableExists(token))
                throw new StoredProgramException($"Variable '{token}' does not exist.");

            return System.Convert.ToInt32(Program.GetVariable(token).Value);
        }

        /// <summary>
        /// Checks the parameters for the poke command.
        /// </summary>
        /// <param name="parameter">The array of parameters to check.</param>
        public override void CheckParameters(string[] parameter) { }
    }
}