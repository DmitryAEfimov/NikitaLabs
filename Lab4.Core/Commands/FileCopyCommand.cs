using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public sealed class FileCopyCommand : ICommand
{
    private readonly IPathResolver _pathResolver;
    private readonly string _sourceInput;
    private readonly string _destDirInput;

    public FileCopyCommand(IPathResolver pathResolver, string? sourceInput, string? destDirInput)
    {
        _pathResolver = pathResolver ?? throw new ArgumentNullException(nameof(pathResolver));
        _sourceInput = sourceInput ?? throw new ArgumentNullException(nameof(sourceInput));
        _destDirInput = destDirInput ?? throw new ArgumentNullException(nameof(destDirInput));
    }

    public string Name => "file copy";

    public void Execute(CommandContext context)
    {
        if (!context.Session.IsConnected || context.Session.FileSystem is null)
            throw new InvalidOperationException("Not connected. Use 'connect' first.");

        if (context.Session.RootPath is null || context.Session.LocalPath is null)
            throw new InvalidOperationException("Invalid session state.");

        string sourceAbs = _pathResolver.ResolvePath(
            context.Session.RootPath,
            context.Session.LocalPath,
            _sourceInput);

        string destDirAbs = _pathResolver.ResolvePath(
            context.Session.RootPath,
            context.Session.LocalPath,
            _destDirInput);

        if (!context.Session.FileSystem.Exists(sourceAbs))
            throw new FileNotFoundException("Source file does not exist.");

        if (!context.Session.FileSystem.Exists(destDirAbs))
            throw new DirectoryNotFoundException("Destination directory does not exist.");

        if (!context.Session.FileSystem.IsDirectory(destDirAbs))
            throw new InvalidOperationException("Destination path is not a directory.");

        if (context.Session.FileSystem.IsDirectory(sourceAbs))
            throw new InvalidOperationException("Source path is a directory, expected a file.");

        context.Session.FileSystem.Copy(sourceAbs, destDirAbs);

        context.Output.WriteLine($"Copied: {_sourceInput} -> {_destDirInput}");
    }
}