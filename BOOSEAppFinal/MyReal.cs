using BOOSE;

namespace BOOSEAppFinal
{
    public class MyReal : Command
    {
        private string name = "";
        private string expr = "";
        private bool hasValue = false;

        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            string text = (paramList ?? "").Trim();

            if (!text.Contains("="))
            {
                name = text;
                hasValue = false;
                return;
            }

            string[] parts = text.Split('=', 2);

            if (parts.Length != 2)
                throw new CommandException("Usage: real x or real x = value");

            name = parts[0].Trim();
            expr = parts[1].Trim();
            hasValue = true;
        }

        public override void Execute()
        {
            if (hasValue)
            {
                double value = MyExpressions.Evaluate(expr);
                MyVariables.Set(name, value);
            }
            else
            {
                MyVariables.Set(name, 0.0);
            }
            System.Windows.Forms.MessageBox.Show($"real set: {name} = {MyVariables.Get(name)}");  //remove when needed

        }

        public override void CheckParameters(string[] parameter)
        {

        }
    }
}