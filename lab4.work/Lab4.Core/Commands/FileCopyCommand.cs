using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileCopyCommand : ICommand
{
    private readonly IPathResolver _pathResolver;

    public string Name => "file copy";

    public FileCopyCommand(IPathResolver pathResolver)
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
            throw new ArgumentException("Usage: file copy [SourcePath] [DestinationPath]");

        string sourceInput = context.Input.Parameters[0];
        string destDirInput = context.Input.Parameters[1];

        string sourceAbs = _pathResolver.ResolvePath(
            context.Session.RootPath,
            context.Session.LocalPath,
            sourceInput);

        string destDirAbs = _pathResolver.ResolvePath(
            context.Session.RootPath,
            context.Session.LocalPath,
            destDirInput);

        if (!context.Session.FileSystem.Exists(sourceAbs))
            throw new FileNotFoundException("Source file does not exist.");

        if (!context.Session.FileSystem.Exists(destDirAbs))
            throw new DirectoryNotFoundException("Destination directory does not exist.");

        if (!context.Session.FileSystem.IsDirectory(destDirAbs))
            throw new InvalidOperationException("Destination path is not a directory.");

        if (context.Session.FileSystem.IsDirectory(sourceAbs))
            throw new InvalidOperationException("Source path is a directory, expected a file.");

        context.Session.FileSystem.Copy(sourceAbs, destDirAbs);

        context.Output.WriteLine("Copied: " + sourceInput + " -> " + destDirInput);
    }
}