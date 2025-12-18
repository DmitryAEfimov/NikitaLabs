using System.Collections.Generic;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class ParsedCommand
{
    public string Group { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public IReadOnlyList<string> Parameters { get; init; } = new List<string>();

    public IReadOnlyDictionary<string, string?> Flags { get; init; }
        = new Dictionary<string, string?>();
}