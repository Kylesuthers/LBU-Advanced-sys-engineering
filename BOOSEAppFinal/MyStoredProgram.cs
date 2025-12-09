using BOOSE;
using System;
using System.Collections;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Holds all variables created during program execution.
    /// 
    /// This class replaces BOOSE's internal StoredProgram variable system
    /// and removes the restrictions present in the DLL version.
    /// 
    /// It stores all variables (e.g., <see cref="MyInteger"/>,
    /// <see cref="MyReal"/>, <see cref="MyArray"/>) as <see cref="MyEval"/>
    /// instances inside a single ArrayList. This allows mixed-type variable tables
    /// just like BOOSE, but without the original limitations.
    /// </summary>
    public class MyStoredProgram
    {
        /// <summary>
        /// The internal list storing all variables created so far.
        /// Each item is a <see cref="MyEval"/> subclass:
        /// MyInteger, MyReal, MyArray, etc.
        /// </summary>
        private readonly ArrayList variables = new ArrayList();

        /// <summary>
        /// Determines whether a variable with the given name exists in the table.
        /// </summary>
        /// <param name="name">The variable name to search for.</param>
        /// <returns>True if the variable exists; otherwise false.</returns>
        public bool VariableExists(string name)
        {
            foreach (var v in variables)
            {
                if (v is MyEval eval && eval.Name == name)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Retrieves a variable by name. Throws an exception if not found.
        /// </summary>
        /// <param name="name">The variable identifier.</param>
        /// <returns>The <see cref="MyEval"/> variable object.</returns>
        /// <exception cref="Exception">Thrown when the variable does not exist.</exception>
        public MyEval GetVariable(string name)
        {
            foreach (var v in variables)
            {
                if (v is MyEval eval && eval.Name == name)
                    return eval;
            }

            throw new Exception($"Variable '{name}' does not exist.");
        }

        /// <summary>
        /// Adds a new variable or updates an existing one.
        /// 
        /// This avoids the BOOSE restriction of "variable cannot be redeclared".
        /// If a variable already exists, it is overwritten with the new one.
        /// </summary>
        /// <param name="variable">The MyEval variable instance to store.</param>
        public void AddOrUpdateVariable(MyEval variable)
        {
            for (int i = 0; i < variables.Count; i++)
            {
                if (variables[i] is MyEval eval && eval.Name == variable.Name)
                {
                    variables[i] = variable;   // overwrite the existing variable
                    return;
                }
            }

            variables.Add(variable); // add as a new variable
        }

        /// <summary>
        /// Clears all stored variables.
        /// Useful for resetting between program runs.
        /// </summary>
        public void Clear()
        {
            variables.Clear();
        }

        /// <summary>
        /// Returns a readable table of all variables for debugging.
        /// </summary>
        public override string ToString()
        {
            string output = "Stored Variables:\n";

            foreach (var v in variables)
            {
                output += "  " + v + "\n";
            }

            return output;
        }
    }
}
