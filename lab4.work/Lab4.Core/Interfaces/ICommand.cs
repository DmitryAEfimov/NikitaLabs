using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public interface ICommand
{
    // string Name { get; }

    // void Execute(CommandContext context);
    void Execute();
}
