using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public sealed class DisconnectCommandBuilder
{
    public DisconnectCommand Build()
    {
        return new DisconnectCommand();
    }
}