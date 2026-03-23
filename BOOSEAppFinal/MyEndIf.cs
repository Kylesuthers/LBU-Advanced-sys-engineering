using BOOSE;
using System.Diagnostics;

namespace BOOSEAppFinal
{
    public class MyEndIf : Command
    {
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, string.Empty);
        }

        public override void Execute()
        {
            Debug.WriteLine("MyEndIf executed");
        }

        public override void CheckParameters(string[] parameter)
        {
        }
    }
}