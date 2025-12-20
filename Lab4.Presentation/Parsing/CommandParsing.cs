namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public sealed class CommandParsing
{
    private readonly List<ITokenHandler> _handlers =
    [
        new CommandWordHandler(),
        new FlagHandler(),
        new ParameterHandler(),
    ];

    public ParseResult Parse(IReadOnlyList<string> tokens)
    {
        if (tokens.Count == 0) throw new ArgumentException("Empty command line.");

        var ctx = new ParseContext(tokens);

        while (ctx.HasMore)
        {
            bool handled = false;

            foreach (ITokenHandler h in _handlers)
            {
                if (!h.CanHandle(ctx)) continue;
                h.Handle(ctx);
                handled = true;
                break;
            }

            if (!handled)
                throw new ArgumentException($"Cannot parse token: '{ctx.Current}'");
        }

        if (ctx.Result.CommandWords.Count == 0)
            throw new ArgumentException("Command name is missing.");

        return ctx.Result;
    }
}