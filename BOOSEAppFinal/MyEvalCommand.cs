using BOOSE;

namespace BOOSEAppFinal
{
    public class MyEvalCommand : Command
    {
        private string varName = "";
        private string expr = "";

        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            var p = paramList.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);

            if (p.Length < 2)
                throw new CommandException("Usage: eval var expression");

            varName = p[0];
            expr = string.Join(" ", p, 1, p.Length - 1);
        }

        public override void Execute()
        {
            double value = GetValue(expr);

            if (!Program.VariableExists(varName))
                Program.AddVariable(new Evaluation { VarName = varName, Value = 0 });

            Program.UpdateVariable(varName, value);
        }

        private double GetValue(string token)
        {
            if (double.TryParse(token, out var n))
                return n;

            if (Program.VariableExists(token))
                return System.Convert.ToDouble(Program.GetVariable(token).Value);

            if (Program.IsExpression(token))
                return double.Parse(Program.EvaluateExpression(token));

            throw new CommandException("Invalid expression.");
        }

        public override void CheckParameters(string[] parameter) { }
    }
}