using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class TreeListCommand : ICommand
{
    private readonly IPathResolver _pathResolver;
    private readonly TreePrinter _treePrinter;

    public string Name => "tree list";

    public TreeListCommand(IPathResolver pathResolver)
    {
        _pathResolver = pathResolver;
        _treePrinter = new TreePrinter(new TreePrintConfig());
    }

    public void Execute(CommandContext context)
    {
        if (!context.Session.IsConnected || context.Session.FileSystem is null)
            throw new InvalidOperationException("Not connected. Use 'connect' first.");

        if (context.Session.RootPath is null || context.Session.LocalPath is null)
            throw new InvalidOperationException("Invalid session state.");

        if (!context.Input.Flags.TryGetValue("-d", out string? depthRaw) ||
            !int.TryParse(depthRaw, out int depth) ||
            depth < 1)
        {
            throw new ArgumentException("Usage: tree list -d <depth>, depth must be >= 1.");
        }

        string startPath = _pathResolver.ResolvePath(
            context.Session.RootPath,
            context.Session.LocalPath,
            ".");

        _treePrinter.Print(
            context.Session.FileSystem,
            startPath,
            context.Output,
            depth);
    }
}