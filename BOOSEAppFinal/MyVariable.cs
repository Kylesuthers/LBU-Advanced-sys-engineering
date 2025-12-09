namespace BOOSEAppFinal
{
    /// <summary>
    /// Base class for all variable types in the interpreter.
    /// Replaces BOOSE Evaluation (as a variable representation).
    /// </summary>
    public abstract class MyVariable
    {
        /// <summary>
        /// Variable name (e.g. "radius", "width").
        /// </summary>
        public string Name { get; }

        protected MyVariable(string name)
        {
            Name = name;
        }
    }
}
