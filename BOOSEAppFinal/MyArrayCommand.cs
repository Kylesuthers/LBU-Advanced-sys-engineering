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

        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            var p = (paramList ?? "").Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
            if (p.Length != 2) throw new CommandException("Usage: array name size");

            name = p[0];
            sizeToken = p[1];
        }

        public override void Execute()
        {
            int size = int.TryParse(sizeToken, out var n)
                ? n
                : System.Convert.ToInt32(Program.GetVariable(sizeToken).Value);

            ArrayStore.Instance.Create(name, size);
        }

        public override void CheckParameters(string[] parameter) { }
    }
}