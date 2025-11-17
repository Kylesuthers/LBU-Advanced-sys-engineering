using BOOSE;
using BOOSEAppFinal;

public class AppCommandFactory : CommandFactory
{
    // Override the MakeCommand method to create custom command objects
    public override ICommand MakeCommand(string commandType)
    {
        // Trim and convert to lower case for comparison        
        // Check for known command types and create corresponding command objects
        commandType = commandType.ToLower().Trim();

        
        if (commandType.Equals("moveto"))
            return new MyMoveTo();
        
        if (commandType.Equals("circle"))
            return new MyCircle();
         
        if (commandType.Equals("drawto")) 
            return new MyDrawTo();

        if (commandType.Equals("rect"))
            return new MyRect();

        if (commandType.Equals("pencolour"))
            return new PenColour();
        if (commandType.Equals("eval"))
            return new Evaluation();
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
            return new Int();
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

        // If command type is not recognized, defer to base factory method
        return base.MakeCommand(commandType);
    }
}
