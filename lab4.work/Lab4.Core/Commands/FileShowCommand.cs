using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileShowCommand : ICommand
{
    private readonly IPathResolver _pathResolver;
    private readonly IFileOutput _fileOutput;

    public string Name => "file show";

    public FileShowCommand(IPathResolver pathResolver, IFileOutput fileOutput)
    {
        _pathResolver = pathResolver;
        _fileOutput = fileOutput;
    }

    public void Execute(CommandContext context)
    {
        if (!context.Session.IsConnected || context.Session.FileSystem is null)
            throw new InvalidOperationException("Not connected. Use 'connect' first.");

        if (context.Session.RootPath is null || context.Session.LocalPath is null)
            throw new InvalidOperationException("Invalid session state.");

        if (context.Input.Parameters.Count < 1)
            throw new ArgumentException("Usage: file show [Path] -m console");

        if (!context.Input.Flags.TryGetValue("-m", out string? mode) || string.IsNullOrWhiteSpace(mode))
            throw new ArgumentException("Missing required flag: -m <Mode> (only 'console' is supported).");

        if (!string.Equals(mode, "console", StringComparison.Ordinal))
            throw new ArgumentException("Unsupported mode. Only 'console' is supported.");

        string inputPath = context.Input.Parameters[0];

        string absolute = _pathResolver.ResolvePath(
            context.Session.RootPath,
            context.Session.LocalPath,
            inputPath);

        if (!context.Session.FileSystem.Exists(absolute))
            throw new FileNotFoundException("File does not exist.");

        if (context.Session.FileSystem.IsDirectory(absolute))
            throw new InvalidOperationException("Target path is a directory, expected a file.");

        context.Session.FileSystem.ReadFile(absolute, _fileOutput);
    }
}