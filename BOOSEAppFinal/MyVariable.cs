namespace BOOSEAppFinal
{
    /// <summary>
    /// Base class for all variable types in the interpreter.
    /// </summary>
    public abstract class MyVariable
    {
        /// <summary>
        /// Variable name (e.g. "radius", "width").
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="MyVariable"/> class with the specified name.
        /// </summary>
        /// <param name="name">The variable name (e.g. "radius", "width").</param>
        protected MyVariable(string name)
        {
            Name = name;
        }
    }
}
