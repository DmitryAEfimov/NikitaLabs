using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public sealed class FileRenameCommand : ICommand
{
    private readonly IPathResolver _pathResolver;
    private readonly string _inputPath;
    private readonly string _newName;

    public FileRenameCommand(IPathResolver pathResolver, string? inputPath, string? newName)
    {
        _pathResolver = pathResolver ?? throw new ArgumentNullException(nameof(pathResolver));
        _inputPath = inputPath ?? throw new ArgumentNullException(nameof(inputPath));
        _newName = newName ?? throw new ArgumentNullException(nameof(newName));
    }

    public string Name => "file rename";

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

        context.Session.FileSystem.Rename(absolute, _newName);
        context.Output.WriteLine($"Renamed: {_inputPath} -> {_newName}");
    }
}