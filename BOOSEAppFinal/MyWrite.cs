using BOOSE;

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
            double value = MyExpressions.Evaluate(expr);

            if (AppCanvas.Current == null)
                throw new CommandException("Canvas is not available.");

            AppCanvas.Current.WriteText(value.ToString());
        }

        public override void CheckParameters(string[] parameter)
        {
        }
    }
}