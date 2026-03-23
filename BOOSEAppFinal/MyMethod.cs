using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents a custom BOOSE method definition.
    /// </summary>
    public class MyMethod : Command
    {
        /// <summary>
        /// Gets or sets the method name.
        /// </summary>
        public new string Name { get; set; } = string.Empty;

        /// <summary>
        /// Checks the parameters for the method and throws an exception if they are invalid.
        /// </summary>
        /// <param name="parameter">An array of parameters to check.</param>
        public override void CheckParameters(string[] parameter)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Stores the method in the current program.
        /// </summary>
        public override void Execute()
        {
            ((MyStoredProgram)Program).methods[Name] = this;
        }

        /// <summary>
        /// Sets the program and parameters for the method.
        /// </summary>
        public override void Set(StoredProgram program, string paramList)
        {
            base.Set(program, paramList);
        }
    }
}