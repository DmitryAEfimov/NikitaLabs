namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public sealed class FlagHandler : ITokenHandler
{
    public bool CanHandle(ParseContext ctx)
    {
        if (!ctx.HasMore) return false;
        return ctx.Current.StartsWith('-');
    }

    public void Handle(ParseContext ctx)
    {
        string flag = ctx.Current;
        string? value = null;

        if (ctx.Index + 1 < ctx.Tokens.Count)
        {
            string next = ctx.Tokens[ctx.Index + 1];
            if (!next.StartsWith('-'))
            {
                value = next;
                ctx.Index += 2;
                ctx.Result.AddFlag(flag, value);
                return;
            }
        }

        ctx.Index += 1;
        ctx.Result.AddFlag(flag, null);
    }
}