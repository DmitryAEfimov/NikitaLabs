using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public sealed class CommandTokenizer
{
    public IReadOnlyList<string> Tokenize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return [];

        var result = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;

        foreach (char c in input)
        {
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
            throw new ArgumentException("Unclosed quote in command line");

        if (current.Length > 0)
            result.Add(current.ToString());

        return result;
    }
}