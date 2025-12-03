using BOOSE;
using BOOSEAppFinal;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Factory for creating application-specific command objects.
    /// Extends <see cref="CommandFactory"/> to support additional commands
    /// used within the BOOSE application.
    /// </summary>
    public class AppCommandFactory : CommandFactory
    {
        /// <summary>
        /// Creates and returns a command object based on the supplied command type.
        /// This method extends the base <see cref="CommandFactory"/> to include
        /// custom commands used within the application.
        /// </summary>
        /// <param name="commandType">
        /// The textual command identifier (e.g., "moveto", "drawto", "circle").
        /// </param>
        /// <returns>
        /// A fully constructed command object matching the given command type.
        /// </returns>
        public override ICommand MakeCommand(string commandType)
        {
            // Standardise the input text for reliable comparison
            commandType = commandType.ToLower().Trim();

            // Match known command identifiers and return the appropriate object
            if (commandType.Equals("moveto"))
                return new MyMoveTo();

            if (commandType.Equals("circle"))
                return new MyCircle();

            // If triangular drawing is implemented later, re-enable these lines
            // if (commandType.Equals("tri"))
            // return new MyTri();

            if (commandType.Equals("drawto"))
                return new MyDrawTo();

            if (commandType.Equals("rect"))
                return new MyRect();

            if (commandType.Equals("pencolour"))
                return new MyPenColour();

            if (commandType.Equals("pen"))
                return new MyPenColour();

            if (commandType.Equals("eval"))
                return new MyEval();

            if (commandType.Equals("if"))
                return new If();
            if (commandType.Equals("end"))
                return new End();
            if (commandType.Equals("else"))
                return new Else();
            if (commandType.Equals("while"))
                return new While();
            if (commandType.Equals("for"))
                return new For();
            if (commandType.Equals("int"))
                return new MyInt();
            if (commandType.Equals("real"))
                return new Real();
            if (commandType.Equals("boolean"))
                return new BOOSE.Boolean();
            if (commandType.Equals("write"))
                return new Write();
            if (commandType.Equals("array"))
                return new BOOSE.Array();
            if (commandType.Equals("poke"))
                return new Poke();
            if (commandType.Equals("peek"))
                return new Peek();
            if (commandType.Equals("cast"))
                return new Cast();
            if (commandType.Equals("method"))
                return new Method();
            if (commandType.Equals("call"))
                return new Call();
            if (commandType.Equals("intdeclarations"))
                return (ICommand)new MyInt();

            // If command type is not recognized, defer to base factory method
            return base.MakeCommand(commandType);
        }
    }
}
