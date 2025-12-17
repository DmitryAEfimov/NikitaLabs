using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class ConnectCommand : ICommand
{
    private readonly IFileSystemFactory _factory;

    public string Name => "connect";

    public ConnectCommand(IFileSystemFactory factory)
    {
        _factory = factory;
    }

    public void Execute(CommandContext context)
    {
        if (context.Session.IsConnected)
            throw new InvalidOperationException("Already connected, disconnect firstly");

        if (context.Input.Parameters.Count < 1)
            throw new ArgumentException("connect [Address] [-m Mode]");

        string address = context.Input.Parameters[0];

        if (!address.StartsWith('/'))
            throw new ArgumentException("Address must start with /");

        string mode = context.Input.Flags.TryGetValue("-m", out string? m) && !string.IsNullOrWhiteSpace(m)
            ? m : "local";

        IFileSystem fs = _factory.Create(mode);

        context.Session.Connect(fs, address);
        context.Output.WriteLine($"Connected: {address} (mode={mode})");
    }
}