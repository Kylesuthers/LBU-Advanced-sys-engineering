using BOOSE;

public class MyParser : Parser
{
    public MyParser(CommandFactory factory, StoredProgram program)
        : base(factory, program)
    {
    }
    /// <summary>
    /// Parses a program string without enforcing the default BOOSE line/variable limit.
    /// This override ensures unit tests can run without hitting restrictions.
    /// </summary>


    public override void ParseProgram(string program)
    {
        string[] lines = program.Split('\n');
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            ParseCommand(line.Trim());
        }
    }
}
