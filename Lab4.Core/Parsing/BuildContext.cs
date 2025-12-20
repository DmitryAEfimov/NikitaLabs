namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public sealed class BuildContext
{
    public required string Key { get; init; }

    public required IReadOnlyList<string> Parameters { get; init; }

    public required IReadOnlyDictionary<string, string?> Flags { get; init; }

    public string RequireParam(int index, string usage)
    {
        if (index >= Parameters.Count)
            throw new ArgumentException(usage);
        return Parameters[index];
    }

    public string RequireFlag(string flag, string usage)
    {
        if (!Flags.TryGetValue(flag, out string? value) || string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(usage);
        return value;
    }

    public string FlagOrDefault(string flag, string defaultValue)
    {
        return Flags.TryGetValue(flag, out string? value) && !string.IsNullOrWhiteSpace(value)
            ? value : defaultValue;
    }
}