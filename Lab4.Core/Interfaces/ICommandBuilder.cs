using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public interface ICommandBuilder
{
    ICommand Build(BuildContext ctx);
}
