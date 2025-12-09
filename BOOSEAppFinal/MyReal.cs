using System;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents a real (floating-point) variable in the custom BOOSE interpreter.
    /// 
    /// This class replaces BOOSE's built-in <c>Real</c> type but without the
    /// restrictions imposed in the original BOOSE DLL. It stores a double-precision
    /// floating-point number and inherits from <see cref="MyEval"/> so that it can
    /// be kept alongside other variable types in <see cref="MyStoredProgram"/>.
    /// </summary>
    public class MyReal : MyVariable
    {
        /// <summary>
        /// The numeric value stored inside this real variable.
        /// </summary>
        public double Value { get; set; }

        /// <summary>
        /// Creates a new real variable with a given name and optional initial value.
        /// </summary>
        /// <param name="name">The identifier used in BOOSE source code (e.g., "radius").</param>
        /// <param name="initialValue">The starting floating-point value (default = 0.0).</param>
        public MyReal(string name, double initialValue = 0.0)
            : base(name)
        {
            Value = initialValue;
        }

        /// <summary>
        /// Returns a readable representation of the variable for debugging or display.
        /// </summary>
        public override string ToString()
        {
            return $"{Name} = {Value}";
        }
    }
}
