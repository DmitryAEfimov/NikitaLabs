namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public sealed class CommandKeyParser
{
    public (string Key, int Consumed) ParseKey(IReadOnlyList<string> tokens)
    {
        if (tokens.Count == 0) throw new ArgumentException("Empty command line.");

        string w1 = tokens[0];

        if (tokens.Count >= 2)
        {
            string w2 = tokens[1];

            if (!w2.StartsWith('-') &&
                !w2.StartsWith(new string(['/']), StringComparison.Ordinal))
            {
                string key2 = $"{w1} {w2}";
                if (key2 is "tree list" or "tree goto" or "file show" or "file copy" or "file move" or "file delete" or "file rename")
                    return (key2, 2);
            }
        }

        return (w1, 1);
    }
}