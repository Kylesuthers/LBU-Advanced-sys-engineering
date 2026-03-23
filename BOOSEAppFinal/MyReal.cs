using BOOSE;
using System.Diagnostics;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents a command to declare or assign a real (double) variable in the BOOSE application.
    /// </summary>
        public class MyReal : Command
    {
        private string name = "";
        private string expr = "";
        private bool hasValue = false;

        /// <summary>
        /// Sets the parameters for the real variable command.
        /// </summary>
        /// <param name="program">The stored program context.</param>
        /// <param name="paramList">The parameter list string.</param>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            string text = (paramList ?? "").Trim();
            Debug.WriteLine($"[MyReal.Set] text='{text}'");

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

            Debug.WriteLine($"[MyReal.Set] name='{name}', expr='{expr}'");
        }

        /// <summary>
        /// Executes the real variable command, assigning a value if provided.
        /// </summary>
        public override void Execute()
        {
            Debug.WriteLine($"[MyReal.Execute] name='{name}', hasValue={hasValue}, expr='{expr}'");
            if (hasValue)
            {
                double value = MyExpressions.Evaluate(expr);
                Debug.WriteLine($"[MyReal.Execute] evaluated value={value}");
                MyVariables.Set(name, value);
            }
            else
            {
                MyVariables.Set(name, 0.0);
            }

        }

        /// <summary>
        /// Checks the parameters for the real variable command.
        /// </summary>
        /// <param name="parameter">The parameters to check.</param>
        public override void CheckParameters(string[] parameter)
        {

        }
    }
}