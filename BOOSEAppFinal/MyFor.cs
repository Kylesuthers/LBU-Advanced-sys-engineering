using System;
using System.Collections.Generic;
using System.Diagnostics;
using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents a FOR-style loop command that supports
    /// var = start to end [step n] syntax and executes
    /// collected body lines for each iteration.
    /// </summary>
    public class MyFor : Command
    {
        private string variableName = "";
        private int startValue, endValue, stepValue = 1;
        private readonly List<string> bodyLines = new();

        /// <summary>
        /// Configures the FOR loop from a parameter list.
        /// Expected formats:
        /// i = 1 to 5
        /// i = 1 to 10 step 2
        /// </summary>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);

            var parts = (paramList ?? "").Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            variableName = parts[0];
            startValue = int.Parse(parts[2]);
            endValue = int.Parse(parts[4]);

            if (parts.Length >= 7 && parts[5].Equals("step", StringComparison.OrdinalIgnoreCase))
                stepValue = int.Parse(parts[6]);
        }

        /// <summary>
        /// Adds a single non-empty line to the FOR loop body.
        /// </summary>
        public void AddBodyLine(string line)
        {
            if (!string.IsNullOrWhiteSpace(line))
                bodyLines.Add(line);
        }

        /// <summary>
        /// Checks the parameters for the FOR loop command.
        /// This implementation is intentionally left empty as parameter validation is handled elsewhere.
        /// </summary>
        /// <param name="parameter">The array of parameters to check.</param>
        public override void CheckParameters(string[] parameter) { }

        /// <summary>
        /// Executes the FOR loop by iterating from start to end using the configured step
        /// and running each body line on every iteration.
        /// </summary>
        public override void Execute()
        {
            if (stepValue == 0)
                throw new Exception("Step cannot be 0.");

            // Ensure loop variable exists
            if (!Program.VariableExists(variableName))
                Program.AddVariable(new Evaluation { VarName = variableName, Value = 0 });

            for (int i = startValue; stepValue > 0 ? i <= endValue : i >= endValue; i += stepValue)
            {
               
                Program.UpdateVariable(variableName, i);
                MyVariables.Set(variableName, i);

                foreach (var line in bodyLines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;
                                        
                    var tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    var commandWord = tokens[0];

                    var paramText = line.Length > commandWord.Length
                        ? line.Substring(commandWord.Length).Trim()
                        : "";

                    
                    var cmd = new AppCommandFactory().MakeCommand(commandWord);
                    if (cmd == null)
                        throw new Exception($"Unknown command in for-body: '{commandWord}'");

                    try
                    {
                        
                        cmd.Set(Program, paramText);

                        
                        // Split parameters BEFORE CheckParameters()
                        var paramTokens = paramText.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        cmd.CheckParameters(paramTokens);

                        
                        cmd.Execute();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(
                            $"FOR body failed at line '{line}' for {variableName}={i}.",
                            ex);
                    }
                }
            }
        }
    }
}
