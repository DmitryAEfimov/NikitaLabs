namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public sealed class ParseContext
{
    public ParseContext(IReadOnlyList<string> tokens)
    {
        Tokens = tokens;
        Result = new ParseResult();
    }

    public IReadOnlyList<string> Tokens { get; }

    public int Index { get; set; }

    public bool HasMore => Index < Tokens.Count;

    public string Current => Tokens[Index];

    public ParseResult Result { get; }

    public void Next() => Index++;
}