using BOOSE;
using System;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Base class for all variable types in the custom BOOSE interpreter.
    /// 
    /// This replaces the original BOOSE <c>Evaluation</c> class and provides a
    /// shared structure for variable types such as <see cref="MyInteger"/>,
    /// <see cref="MyReal"/>, and <see cref="MyArray"/>.
    /// 
    /// Each variable has:
    /// - A <see cref="Name"/> (identifier in BOOSE source code)
    /// - A concrete value stored in its subclass
    /// 
    /// The interpreter stores all variables polymorphically as <see cref="MyEval"/>
    /// instances within <see cref="MyStoredProgram"/>. This allows mixed-type
    /// variable tables (int, real, arrays) similar to BOOSE.
    /// 
    /// This class does NOT perform expression evaluation or assignment. Those are
    /// handled separately by command classes (e.g. MyAssign).
    /// </summary>
    public abstract class MyEval
    {
        /// <summary>
        /// The BOOSE-visible variable name, e.g. "radius" or "width".
        /// </summary>
        public string Name { get; protected set; }

        /// <summary>
        /// Creates a variable with the specified name.
        /// </summary>
        /// <param name="name">The identifier used in BOOSE source code.</param>
        protected MyEval(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Variable name cannot be empty.");

            Name = name.Trim();
        }

        /// <summary>
        /// Returns a readable string for debugging.
        /// Subclasses should override this to include their value.
        /// </summary>
        public override string ToString()
        {
            return $"{Name} (variable)";
        }
    }
}
