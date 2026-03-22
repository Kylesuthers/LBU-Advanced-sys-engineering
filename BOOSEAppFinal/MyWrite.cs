using BOOSE;
using System.Globalization;

namespace BOOSEAppFinal
{
    public class MyWrite : Command
    {
        private string expr = "";

        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
            expr = paramList.Trim();
        }

        public override void Execute()
        {
            if (AppCanvas.Current == null)
                throw new CommandException("Canvas is not available.");

            string output;

            if (MyVariables.Exists(expr))
            {
                output = MyVariables.Get(expr).ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                double value = MyExpressions.Evaluate(expr);
                output = value.ToString(CultureInfo.InvariantCulture);
            }

            AppCanvas.Current.WriteText(output);
        }

        public override void CheckParameters(string[] parameter)
        {
        }
    }
}