using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents a command to declare a real variable, optionally assigning it a value.
    /// Usage: real x or real x = value
    /// </summary>
    public class MyReal : Command
    {
        private string name = "";
        private string expr = "";
        private bool hasValue = false;

        /// <inheritdoc/>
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

            string[] parts = text.Split('=');

            if (parts.Length != 2)
                throw new CommandException("Usage: real x or real x = value");

            name = parts[0].Trim();
            expr = parts[1].Trim();
            hasValue = true;
        }

        /// <inheritdoc/>
        public override void Execute()
        {
            if (hasValue)
                MyVariables.Set(name, MyExpressions.Evaluate(expr));
            else
                MyVariables.Set(name, 0.0);
        }

        /// <inheritdoc/>
        public override void CheckParameters(string[] parameter)
        {
        }
    }
}