using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public class CommandParser
{
    public ParsedCommand Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Empty command line.");

        List<string> tokens = Tokenize(input);

        if (tokens.Count == 0)
            throw new ArgumentException("Empty command line.");
        string group = string.Empty;
        string name;
        int idx = 0;

        if (tokens[0] is "tree" or "file")
        {
            if (tokens.Count < 2)
                throw new ArgumentException("Incomplete command.");

            group = tokens[0];
            name = tokens[1];
            idx = 2;
        }
        else
        {
            name = tokens[0];
            idx = 1;
        }

        var parameters = new List<string>();
        var flags = new Dictionary<string, string?>(StringComparer.Ordinal);

        while (idx < tokens.Count)
        {
            string token = tokens[idx];

            if (token.StartsWith(new string(['-']), StringComparison.Ordinal))
            {
                string flagName = token;

                string? flagValue = null;
                if (idx + 1 < tokens.Count && !tokens[idx + 1].StartsWith(new string(['-']), StringComparison.Ordinal))
                {
                    flagValue = tokens[idx + 1];
                    idx += 2;
                }
                else
                {
                    idx += 1;
                }

                flags[flagName] = flagValue;
            }
            else
            {
                parameters.Add(token);
                idx += 1;
            }
        }

        return new ParsedCommand
        {
            Group = group,
            Name = name,
            Parameters = parameters,
            Flags = flags,
        };
    }

    private static List<string> Tokenize(string input)
    {
        var result = new List<string>();
        var current = new System.Text.StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];

            if (c == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (!inQuotes && char.IsWhiteSpace(c))
            {
                if (current.Length > 0)
                {
                    result.Add(current.ToString());
                    current.Clear();
                }

                continue;
            }

            current.Append(c);
        }

        if (inQuotes)
            throw new ArgumentException("Unclosed quote in command line.");

        if (current.Length > 0)
            result.Add(current.ToString());

        return result;
    }
}