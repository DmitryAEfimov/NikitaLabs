using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public sealed class FileDeleteCommand : ICommand
{
    private readonly IPathResolver _pathResolver;
    private readonly string _inputPath;

    public FileDeleteCommand(IPathResolver pathResolver, string? inputPath)
    {
        _pathResolver = pathResolver ?? throw new ArgumentNullException(nameof(pathResolver));
        _inputPath = inputPath ?? throw new ArgumentNullException(nameof(inputPath));
    }

    public string Name => "file delete";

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
            throw new FileNotFoundException("File or directory does not exist.");

        context.Session.FileSystem.Delete(absolute);
        context.Output.WriteLine($"Deleted: {_inputPath}");
    }
}