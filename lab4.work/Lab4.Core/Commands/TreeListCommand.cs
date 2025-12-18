using System;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class TreeListCommand(IPathResolver pathResolver) : ICommand
{
    private readonly TreePrinter _treePrinter = new(new TreePrintConfig());

    public string Name => "tree list";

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

        var startPath = pathResolver.ResolvePath(
            context.Session.RootPath,
            context.Session.LocalPath,
            ".");

        if (fs.IsDirectory(startPath))
        {
            rootPath = new PrintableDirectory(depth);
        }
        else
        {
            rootPath = new PrintableFile(depth);
        }
             
        _treePrinter.Print(
            context.Session.FileSystem,
            rootPath,
            context.Output,
            depth);
    }
}