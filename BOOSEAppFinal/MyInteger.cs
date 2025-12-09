using BOOSE;
using System;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents an integer variable within the custom BOOSE interpreter.
    /// 
    /// This class replaces the original BOOSE <c>Int</c> implementation,
    /// but without the built-in restrictions placed in the BOOSE DLL.
    /// 
    /// A <see cref="MyInteger"/> holds:
    /// - The variable name (inherited from <see cref="MyEval"/>)
    /// - The integer value assigned to it
    /// 
    /// It is stored inside <see cref="MyStoredProgram"/> alongside other
    /// variable types (e.g., <see cref="MyReal"/>, <see cref="MyArray"/>),
    /// allowing mixed-type variable tables like BOOSE expects.
    /// </summary>
    public class MyInteger : MyVariable
    {
        /// <summary>
        /// The current integer value assigned to this variable.
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        /// Creates a new integer variable with a given name and optional starting value.
        /// </summary>
        /// <param name="name">The identifier of the variable, e.g., "width".</param>
        /// <param name="initialValue">Initial numeric value (default = 0).</param>
        public MyInteger(string name, int initialValue = 0)
            : base(name)
        {
            Value = initialValue;
        }

        /// <summary>
        /// Returns a string representation for debugging or output.
        /// </summary>
        public override string ToString()
        {
            return $"{Name} = {Value}";
        }
    }
}
