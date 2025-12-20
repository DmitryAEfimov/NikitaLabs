using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public sealed class ConnectTokenParser : ICommandTokenParser
{
    private readonly IFileSystemFactory _factory;

    public ConnectTokenParser(IFileSystemFactory factory)
    {
        _factory = factory;
    }

    public string Key => "connect";

    public Core.Interfaces.ICommand Parse(ParseResult parsed)
    {
        if (parsed.Parameters.Count < 1)
            throw new ArgumentException("Usage: connect [Address] [-m Mode]");

        string address = parsed.Parameters[0];
        if (!address.StartsWith('/'))
            throw new ArgumentException("Address must be an absolute unix path (start with '/').");

        string mode = "local";
        if (parsed.Flags.TryGetValue("-m", out string? m) && !string.IsNullOrWhiteSpace(m))
            mode = m;

        if (!string.Equals(mode, "local", StringComparison.Ordinal))
            throw new ArgumentException("Unsupported mode. Only 'local' is supported.");

        var builder = new ConnectCommandBuilder(_factory);
        builder.SetAddress(address);
        builder.SetMode(mode);

        return builder.Build();
    }
}