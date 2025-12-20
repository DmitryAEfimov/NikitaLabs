using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

    public sealed class ConnectCommand : ICommand
{
    private readonly IFileSystemFactory _factory;
    private readonly string _address;
    private readonly string _mode;

    public ConnectCommand(IFileSystemFactory factory, string? address, string mode)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _address = address ?? throw new ArgumentNullException(nameof(address));
        _mode = mode ?? throw new ArgumentNullException(nameof(mode));
    }

    public string Name => "connect";

    public void Execute(CommandContext context)
    {
        if (context.Session.IsConnected)
            throw new InvalidOperationException("Already connected, disconnect first.");

        IFileSystem fs = _factory.Create(_mode);
        context.Session.Connect(fs, _address);

        context.Output.WriteLine($"Connected: {_address} (mode={_mode})");
    }
}