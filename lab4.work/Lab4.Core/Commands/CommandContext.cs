using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class CommandContext(SessionContext session, IOutput output)
{
    public SessionContext Session { get; } = session;

    public IOutput Output { get; } = output;
}
