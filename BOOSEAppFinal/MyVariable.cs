using System;
using System.Collections.Generic;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Stores variables for the interpreter.
    /// </summary>
    public static class MyVariables
    {
        private static readonly Dictionary<string, double> values = [];

        /// <summary>
        /// Checks if a variable exists.
        /// </summary>
        public static bool Exists(string name) => values.ContainsKey(name);

        /// <summary>
        /// Creates or updates a variable.
        /// </summary>
        public static void Set(string name, double value) => values[name] = value;

        /// <summary>
        /// Gets the value of a variable.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the variable does not exist.
        /// </exception>
        public static double Get(string name)
        {
            if (!Exists(name))
                throw new InvalidOperationException($"Variable '{name}' has not been declared.");

            return values[name];
        }

        /// <summary>
        /// Exposes all stored variables for expression evaluation.
        /// Used by MyExpressions to replace variable names with values.
        /// </summary>
        public static IReadOnlyDictionary<string, double> All => values;  // ⭐ ADDED
    }
}
