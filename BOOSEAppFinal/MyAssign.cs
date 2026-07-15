using System;
using System.Diagnostics;
using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents a custom assignment command in the BOOSE language.
    /// This command allows variables to be assigned values using expressions (e.g., x = 10 or x = y + 5).
    /// </summary>
    public class MyAssign : Command
    {
        /// <summary>
        /// The name of the variable being assigned.
        /// </summary>
        private string name = "";

        /// <summary>
        /// The expression to evaluate and assign to the variable.
        /// </summary>
        private string expr = "";

        /// <summary>
        /// Initialises the command by parsing the parameter list into a variable name and expression.
        /// </summary>
        /// <param name="program">The stored programme instance.</param>
        /// <param name="paramList">The parameter string in the format "variable = expression".</param>
        /// <exception cref="CommandException">
        /// Thrown if the parameter list is not in the correct format.
        /// </exception>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            Debug.WriteLine($"[MyAssign.Set] paramList='{paramList}'");

            var parts = paramList.Split('=');

            if (parts.Length != 2)
                throw new CommandException("Usage: x = expression");

            name = parts[0].Trim();
            expr = parts[1].Trim();

            Debug.WriteLine($"[MyAssign.Set] name='{name}', expr='{expr}'");
        }

        /// <summary>
        /// Executes the assignment by evaluating the expression and storing the result in the variable store.
        /// </summary>
        public override void Execute()
        {
            Debug.WriteLine($"[MyAssign.Execute] name='{name}', expr='{expr}'");
            double value = GetValue(expr);
            Debug.WriteLine($"[MyAssign.Execute] value={value}");
            MyVariables.Set(name, value);
        }

        /// <summary>
        /// Resolves a token into a numeric value.
        /// The token may represent:
        /// <list type="bullet">
        /// <item><description>A numeric literal (e.g., 10)</description></item>
        /// <item><description>An existing variable name</description></item>
        /// <item><description>An expression evaluated via <see cref="MyExpressions"/></description></item>
        /// </list>
        /// </summary>
        /// <param name="token">The token or expression to evaluate.</param>
        /// <returns>The resolved numeric value.</returns>
        private double GetValue(string token)
        {
            if (double.TryParse(token, out var n))
                return n;

            if (MyVariables.Exists(token))
                return MyVariables.Get(token);

            return MyExpressions.Evaluate(token);
        }

        /// <summary>
        /// Validates the parameters for the command.
        /// Not required in this implementation, as validation is handled in <see cref="Set"/>.
        /// </summary>
        /// <param name="parameter">The parameter array.</param>
        public override void CheckParameters(string[] parameter) { }
    }
}