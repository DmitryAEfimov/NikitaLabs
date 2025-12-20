namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public sealed class CommandWordHandler : ITokenHandler
{
    public bool CanHandle(ParseContext ctx)
    {
        if (!ctx.HasMore) return false;
        return !ctx.Current.StartsWith('-') && ctx.Result.CommandWords.Count < 2;
    }

    public void Handle(ParseContext ctx)
    {
        ctx.Result.AddCommandWord(ctx.Current);
        ctx.Next();
    }
}