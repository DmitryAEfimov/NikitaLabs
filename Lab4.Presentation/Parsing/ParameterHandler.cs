namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public sealed class ParameterHandler : ITokenHandler
{
    public bool CanHandle(ParseContext ctx)
    {
        if (!ctx.HasMore) return false;
        return !ctx.Current.StartsWith('-');
    }

    public void Handle(ParseContext ctx)
    {
        ctx.Result.AddParameter(ctx.Current);
        ctx.Next();
    }
}