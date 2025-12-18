using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class CommandContext(SessionContext session, ParsedCommand input, IOutput output)
{
    public SessionContext Session { get; } = session;

    public ParsedCommand Input { get; } = input;

    public IOutput Output { get; } = output;
}
