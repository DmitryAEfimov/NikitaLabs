namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public interface ITokenHandler
{
    bool CanHandle(ParseContext ctx);

    void Handle(ParseContext ctx);
}