using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class CommandContext
{
    public SessionContext Session { get; }

    public ParsedCommand Input { get; }

    public IOutput Output { get; }

    public CommandContext(SessionContext session, ParsedCommand input, IOutput output)
    {
        Session = session;
        Input = input;
        Output = output;
    }
}
