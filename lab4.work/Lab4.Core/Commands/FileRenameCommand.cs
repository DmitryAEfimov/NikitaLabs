using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileRenameCommand : ICommand
{
    private readonly IPathResolver _pathResolver;

    public string Name => "file rename";

    public FileRenameCommand(IPathResolver pathResolver)
    {
        _pathResolver = pathResolver;
    }

    public void Execute(CommandContext context)
    {
        if (!context.Session.IsConnected || context.Session.FileSystem is null)
            throw new InvalidOperationException("Not connected. Use 'connect' first.");

        if (context.Session.RootPath is null || context.Session.LocalPath is null)
            throw new InvalidOperationException("Invalid session state.");

        if (context.Input.Parameters.Count < 2)
            throw new ArgumentException("Usage: file rename [Path] [Name]");

        string inputPath = context.Input.Parameters[0];
        string newName = context.Input.Parameters[1];

        string absolute = _pathResolver.ResolvePath(
            context.Session.RootPath,
            context.Session.LocalPath,
            inputPath);

        if (!context.Session.FileSystem.Exists(absolute))
            throw new FileNotFoundException("File does not exist.");

        if (newName.Contains("/", StringComparison.Ordinal) ||
            newName.Contains("\\", StringComparison.Ordinal))
        {
            throw new ArgumentException("New name must not contain path separators.");
        }

        context.Session.FileSystem.Rename(absolute, newName);

        context.Output.WriteLine(
            "Renamed: " + inputPath + " -> " + newName);
    }
}