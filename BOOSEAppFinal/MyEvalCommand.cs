using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents a command that evaluates an expression and assigns its value to a variable in the program.
    /// </summary>
    public class MyEvalCommand : Command
    {
        private string varName = "";
        private string expr = "";

        /// <summary>
        /// Sets the program and parameter list for the eval command.
        /// </summary>
        /// <param name="program">The program in which the command is executed.</param>
        /// <param name="paramList">The parameter list containing the variable name and expression.</param>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            var p = paramList.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);

            if (p.Length < 2)
                throw new CommandException("Usage: eval var expression");

            varName = p[0];
            expr = string.Join(" ", p, 1, p.Length - 1);
        }

        /// <summary>
        /// Executes the eval command, evaluating the expression and updating the specified variable in the program.
        /// </summary>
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

        /// <summary>
        /// Checks the parameters for the eval command. This implementation does not perform any checks.
        /// </summary>
        /// <param name="parameter">The parameters to check.</param>
        public override void CheckParameters(string[] parameter) { }
    }
}