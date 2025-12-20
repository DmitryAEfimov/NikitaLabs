namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public sealed class CommandParserRegistry
{
    private readonly Dictionary<string, ICommandTokenParser> _parsers = new(StringComparer.Ordinal);

    public void Register(ICommandTokenParser parser)
    {
        _parsers[parser.Key] = parser;
    }

    public ICommandTokenParser Resolve(string key)
    {
        return _parsers.TryGetValue(key, out ICommandTokenParser? p)
            ? p
            : throw new InvalidOperationException($"Unknown command: {key}");
    }
}