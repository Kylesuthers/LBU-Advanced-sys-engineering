using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Creates an integer array.
    /// Usage: array name size
    /// </summary>
    public class MyArrayCommand : Command
    {
        private string name = "";
        private string sizeToken = "";

        /// <summary>
        /// Sets the parameters for the array command.
        /// </summary>
        /// <param name="program">The stored program context.</param>
        /// <param name="paramList">The parameter list containing the array name and size.</param>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            var p = (paramList ?? "").Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
            if (p.Length != 2) throw new CommandException("Usage: array name size");

            name = p[0];
            sizeToken = p[1];
        }

        /// <summary>
        /// Executes the command to create an integer array with the specified name and size.
        /// </summary>
        public override void Execute()
        {
            int size = int.TryParse(sizeToken, out var n)
                ? n
                : System.Convert.ToInt32(Program.GetVariable(sizeToken).Value);

            ArrayStore.Instance.Create(name, size);
        }

        /// <summary>
        /// Checks the parameters for the array command. (No implementation required.)
        /// </summary>
        /// <param name="parameter">The parameters to check.</param>
        public override void CheckParameters(string[] parameter) { }
    }
}