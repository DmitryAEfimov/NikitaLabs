using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public sealed class TreeListCommand : ICommand
{
    private readonly IPathResolver _pathResolver;
    private readonly int _depth;
    private readonly TreePrinter _printer;

    public TreeListCommand(IPathResolver pathResolver, int depth, TreePrintConfig config)
    {
        _pathResolver = pathResolver;
        _depth = depth;
        _printer = new TreePrinter(config);
    }

    public string Name => "tree list";

    public void Execute(CommandContext context)
    {
        if (!context.Session.IsConnected || context.Session.FileSystem is null)
            throw new InvalidOperationException("Not connected. Use 'connect' first.");

        if (context.Session.RootPath is null || context.Session.LocalPath is null)
            throw new InvalidOperationException("Invalid session state");

        string startPath = _pathResolver.ResolvePath(
            context.Session.RootPath,
            context.Session.LocalPath,
            ".");

        IFileSystemNode root = context.Session.FileSystem.IsDirectory(startPath)
            ? new DirectoryNode(context.Session.FileSystem, startPath)
            : new FileNode(startPath);

        _printer.Print(root, context.Output, _depth);
    }
}