using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public sealed class FileShowCommand : ICommand
{
    private readonly IPathResolver _pathResolver;
    private readonly IFileOutput _fileOutput;
    private readonly string _inputPath;

    public FileShowCommand(IPathResolver pathResolver, IFileOutput fileOutput, string? inputPath)
    {
        _pathResolver = pathResolver ?? throw new ArgumentNullException(nameof(pathResolver));
        _fileOutput = fileOutput ?? throw new ArgumentNullException(nameof(fileOutput));
        _inputPath = inputPath ?? throw new ArgumentNullException(nameof(inputPath));
    }

    public string Name => "file show";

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
            throw new FileNotFoundException("File does not exist.");

        if (context.Session.FileSystem.IsDirectory(absolute))
            throw new InvalidOperationException("Target path is a directory, expected a file.");

        context.Session.FileSystem.ReadFile(absolute, _fileOutput);
    }
}