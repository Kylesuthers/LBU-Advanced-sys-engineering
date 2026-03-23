using System.Collections.Generic;
using System.Diagnostics;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Provides a static collection of named variables and methods to manage them.
    /// </summary>
    public static class MyVariables
    {
        /// <summary>
        /// Gets the dictionary containing all variable names and their values.
        /// </summary>
        public static Dictionary<string, double> All { get; } = new();

        /// <summary>
        /// Sets the value of a variable with the specified name.
        /// </summary>
        /// <param name="name">The name of the variable.</param>
        /// <param name="value">The value to assign.</param>
        public static void Set(string name, double value)
        {
            name = name.Trim().ToLower();
            Debug.WriteLine($"[MyVariables.Set] name='{name}', value={value}");
            All[name] = value;
        }

        /// <summary>
        /// Determines whether a variable with the specified name exists.
        /// </summary>
        /// <param name="name">The name of the variable.</param>
        /// <returns>True if the variable exists; otherwise, false.</returns>
        public static bool Exists(string name)
        {
            name = name.Trim().ToLower();
            Debug.WriteLine($"[MyVariables.Exists] name='{name}' => {All.ContainsKey(name)}");
            return All.ContainsKey(name);
        }

        /// <summary>
        /// Gets the value of a variable with the specified name.
        /// </summary>
        /// <param name="name">The name of the variable.</param>
        /// <returns>The value of the variable.</returns>
        public static double Get(string name)
        {
            name = name.Trim().ToLower();
            Debug.WriteLine($"[MyVariables.Get] name='{name}', value={All[name]}");
            return All[name];
        }

        /// <summary>
        /// Clears all variables from the collection.
        /// </summary>
        public static void Clear()
        {
            All.Clear();
        }
    }
}