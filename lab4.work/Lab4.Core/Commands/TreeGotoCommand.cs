using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public sealed class TreeGotoCommand : ICommand
{
    private readonly IPathResolver _pathResolver;
    private readonly string _inputPath;

    public TreeGotoCommand(IPathResolver pathResolver, string? inputPath)
    {
        _pathResolver = pathResolver ?? throw new ArgumentNullException(nameof(pathResolver));
        _inputPath = inputPath ?? throw new ArgumentNullException(nameof(inputPath));
    }

    public string Name => "tree goto";

    public void Execute(CommandContext context)
    {
        if (!context.Session.IsConnected || context.Session.FileSystem is null)
            throw new InvalidOperationException("Not connected. Use 'connect' first.");

        if (context.Session.RootPath is null || context.Session.LocalPath is null)
            throw new InvalidOperationException("Invalid session state.");

        string absolute = _pathResolver.ResolvePath(
            context.Session.RootPath,
            context.Session.LocalPath,
            _inputPath);

        if (!context.Session.FileSystem.Exists(absolute))
            throw new DirectoryNotFoundException("Directory does not exist");

        if (!context.Session.FileSystem.IsDirectory(absolute))
            throw new InvalidOperationException("Target path is not a directory");

        string root = context.Session.RootPath.TrimEnd('/');
        string rel;

        if (string.Equals(absolute, root, StringComparison.Ordinal))
        {
            rel = string.Empty;
        }
        else
        {
            if (!absolute.StartsWith(root + "/", StringComparison.Ordinal))
                throw new InvalidOperationException("Resolved path is outside of root");

            rel = absolute.Substring(root.Length + 1);
        }

        context.Session.SetLocalPath(rel);
        context.Output.WriteLine("Current directory changed to: /" + rel);
    }
}