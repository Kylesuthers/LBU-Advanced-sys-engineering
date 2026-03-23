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

            if (commandType.Equals("drawto"))
                return new MyDrawTo();

            if (commandType.Equals("rect"))
                return new MyRect();

            if (commandType.Equals("pencolour"))
                return new MyPenColour();

            if (commandType.Equals("pen"))
                return new MyPenColour();

            if (commandType.Equals("eval"))
                return new MyEvalCommand();

            if (commandType.Equals("if"))
                return new MyIf();
            // Handle multi-word commands
            if (commandType == "end if" || commandType == "endif")
                return new MyEndIf();

            if (commandType == "end while" || commandType == "end")
                return new MyEnd();

            if (commandType.Equals("endif"))
                return new MyEndIf();
            if (commandType.Equals("else"))
                return new MyElse();
            if (commandType.Equals("while"))
                return new MyWhile();
            if (commandType.Equals("for"))
                return new For();
            if (commandType.Equals("int"))
                return new MyInt();
            if (commandType.Equals("real"))
                return new MyReal();
            if (commandType.Equals("boolean"))
                return new MyBoolean();
            if (commandType.Equals("write"))
                return new MyWrite();
            if (commandType.Equals("array"))
                return new MyArrayCommand();
            if (commandType.Equals("poke"))
                return new MyPoke();
            if (commandType.Equals("peek"))
                return new MyPeek();
            if (commandType.Equals("cast"))
                return new MyCast();
            if (commandType.Equals("method"))
                return new MyMethod();
            if (commandType.Equals("call"))
                return new MyCall();


            // If command type is not recognized, defer to base factory method
            return base.MakeCommand(commandType);
        }
    }
}
