namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public sealed class ParseResult
{
    private readonly List<string> _commandWords = new();
    private readonly List<string> _parameters = new();
    private readonly Dictionary<string, string?> _flags = new(StringComparer.Ordinal);

    public IReadOnlyList<string> CommandWords => _commandWords;

    public IReadOnlyList<string> Parameters => _parameters;

    public IReadOnlyDictionary<string, string?> Flags => _flags;

    public string Key =>
        _commandWords.Count switch
        {
            0 => string.Empty,
            1 => _commandWords[0],
            _ => $"{_commandWords[0]} {_commandWords[1]}",
        };

    public void AddCommandWord(string word) => _commandWords.Add(word);

    public void AddParameter(string value) => _parameters.Add(value);

    public void AddFlag(string name, string? value) => _flags[name] = value;
}