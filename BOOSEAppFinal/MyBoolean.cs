using BOOSE;
using System;
using System.Diagnostics;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Declares or assigns a boolean variable.
    /// Supports: boolean x = true, boolean x = false, boolean x = flag1 && flag2
    /// </summary>
    public class MyBoolean : Command, ICommand
    {
        private string name = "";
        private string expr = "";
        private bool hasValue;

        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            string text = (paramList ?? string.Empty).Trim();
            Debug.WriteLine($"[MyBoolean.Set] text='{text}'");

            if (!text.Contains('='))
            {
                name = text;
                hasValue = false;
                return;
            }

            string[] parts = text.Split('=', 2);

            if (parts.Length != 2)
                throw new CommandException("Usage: boolean x or boolean x = true|false|expression");

            name = parts[0].Trim();
            expr = parts[1].Trim();
            hasValue = true;
        }

        /// <summary>
        /// Executes the boolean command, evaluating the expression if present and storing the result.
        /// </summary>
        public override void Execute()
        {
            Debug.WriteLine($"[MyBoolean.Execute] name='{name}', hasValue={hasValue}, expr='{expr}'");

            bool value = false;

            if (hasValue)
            {
                value = EvaluateBoolean(expr);
            }

            // Store boolean as 1 (true) or 0 (false)
            MyVariables.Set(name, value ? 1 : 0);
        }


        private static bool EvaluateBoolean(string text)
        {
            text = text.Trim();

            if (bool.TryParse(text, out bool result))
                return result;

            string[] operators = { "&&", "||", "==", "!=", "<=", ">=", "<", ">" };

            foreach (string op in operators)
            {
                int index = text.IndexOf(op, StringComparison.Ordinal);
                if (index > -1)
                {
                    string left = text.Substring(0, index).Trim();
                    string right = text[(index + op.Length)..].Trim();

                    return op switch
                    {
                        "&&" => EvaluateBoolean(left) && EvaluateBoolean(right),
                        "||" => EvaluateBoolean(left) || EvaluateBoolean(right),
                        "==" => EvaluateValue(left) == EvaluateValue(right),
                        "!=" => EvaluateValue(left) != EvaluateValue(right),
                        "<" => EvaluateValue(left) < EvaluateValue(right),
                        ">" => EvaluateValue(left) > EvaluateValue(right),
                        "<=" => EvaluateValue(left) <= EvaluateValue(right),
                        ">=" => EvaluateValue(left) >= EvaluateValue(right),
                        _ => throw new CommandException("Invalid boolean expression.")
                    };
                }
            }

            if (MyVariables.Exists(text))
                return MyVariables.Get(text) != 0;

            throw new CommandException($"Invalid boolean value: {text}");
        }

        private static double EvaluateValue(string text)
        {
            if (bool.TryParse(text, out bool b))
                return b ? 1 : 0;

            if (MyVariables.Exists(text))
                return MyVariables.Get(text);

            return MyExpressions.Evaluate(text);
        }

        public override void CheckParameters(string[] parameter)
        {
        }
    }
}