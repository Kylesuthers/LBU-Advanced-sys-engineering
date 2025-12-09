using System;
using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Replacement for the BOOSE 'eval' command.
    /// Syntax:
    ///     eval x 5 + radius
    ///
    /// Responsibilities:
    ///  - Extract variable name
    ///  - Extract RHS expression
    ///  - Evaluate expression
    ///  - Store result in MyStoredProgram
    /// </summary>
    public class MyEvalCommand : MyCommand
    {
        public string VarName { get; private set; } = string.Empty;
        public string Expression { get; private set; } = string.Empty;

        /// <summary>
        /// parameters[0] = variable name
        /// parameters[1..] = expression tokens
        /// </summary>
        public override void CheckParameters(string[] parameters)
        {
            if (parameters.Length < 2)
                throw new CommandException("Usage: eval <variable> <expression>");

            VarName = parameters[0];
            Expression = string.Join(" ", parameters, 1, parameters.Length - 1);
        }

        /// <summary>
        /// Evaluate the expression and place into the variable table.
        /// </summary>
        public override void Execute()
        {
            if (!CanRun)
                return;

            double result = MyExpressions.Evaluate(Expression, Program);

            if (Program.VariableExists(VarName))
            {
                var variable = Program.GetVariable(VarName);

                switch (variable)
                {
                    case MyInteger i:
                        i.Value = (int)result;
                        break;

                    case MyReal r:
                        r.Value = result;
                        break;

                    case MyArray a:
                        throw new CommandException("Cannot assign entire array via eval. Use poke.");
                }
            }
            else
            {
                // Auto-create a new variable depending on type of result.
                if (Math.Abs(result % 1) < 0.000001)
                    Program.AddOrUpdateVariable(new MyInteger(VarName, (int)result));
                else
                    Program.AddOrUpdateVariable(new MyReal(VarName, result));
            }
        }
    }
}
