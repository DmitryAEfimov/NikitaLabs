using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public sealed class ConnectCommandBuilder
{
    private readonly IFileSystemFactory _factory;

    public ConnectCommandBuilder(IFileSystemFactory factory)
    {
        _factory = factory;
    }

    public string? Address { get; private set; } = null;

    public string Mode { get; private set; } = "local";

    public void SetAddress(string address) => Address = address;

    public void SetMode(string mode) => Mode = mode;

    public ConnectCommand Build()
    {
        return new ConnectCommand(_factory, Address, Mode);
    }
}