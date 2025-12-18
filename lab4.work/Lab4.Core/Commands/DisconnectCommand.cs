using System;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class DisconnectCommand : ICommand
{
    public string Name => "disconnect";

    public void Execute(CommandContext context)
    {
        if (!context.Session.IsConnected)
            throw new InvalidOperationException("No connection");

        context.Session.Disconnect();
        context.Output.WriteLine("Disconnected");
    }
}