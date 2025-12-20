using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public interface ICommandTokenParser
{
    string Key { get; }

    ICommand Parse(ParseResult parsed);
}
