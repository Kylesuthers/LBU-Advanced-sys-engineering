using BOOSE;

namespace BOOSEAppFinal
{
    public class MyAssign : Command
    {
        private string name = "";
        private string expr = "";

        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            var parts = paramList.Split('=');

            if (parts.Length != 2)
                throw new CommandException("Usage: x = expression");

            name = parts[0].Trim();
            expr = parts[1].Trim();
        }

        public override void Execute()
        {
            double value = GetValue(expr);
            MyVariables.Set(name, value);
        }

        private double GetValue(string token)
        {
            if (double.TryParse(token, out var n))
                return n;

            if (MyVariables.Exists(token))
                return MyVariables.Get(token);

            return MyExpressions.Evaluate(token);
        }

        public override void CheckParameters(string[] parameter) { }
    }
}