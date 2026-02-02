using System.Collections.Generic;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Simple global variable table used by MyExpressions when a program reference
    /// is not available (e.g., from drawing commands).
    /// </summary>
    public static class MyVariables
    {
        /// <summary>
        /// Stores numeric values for variables by name.
        /// </summary>
        public static Dictionary<string, double> All { get; } = new();

        /// <summary>
        /// Adds or updates a variable value.
        /// </summary>
        public static void Set(string name, double value)
        {
            All[name] = value;
        }

        /// <summary>
        /// Clears all stored variables.
        /// </summary>
        public static void Clear()
        {
            All.Clear();
        }
    }
}
