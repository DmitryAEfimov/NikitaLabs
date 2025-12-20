namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services;

public class TreePrintConfig
{
    public string Vertical { get; init; } = "|   ";

    public string Branch { get; init; } = "+-- ";

    public string LastBranch { get; init; } = "\\-- ";

    public string Indent { get; init; } = "    ";
}