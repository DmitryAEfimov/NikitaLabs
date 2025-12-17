using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class FileDeleteCommand : ICommand
{
    private readonly IPathResolver _pathResolver;

    public string Name => "file delete";

    public FileDeleteCommand(IPathResolver pathResolver)
    {
        _pathResolver = pathResolver;
    }

    public void Execute(CommandContext context)
    {
        if (!context.Session.IsConnected || context.Session.FileSystem is null)
            throw new InvalidOperationException("Not connected. Use 'connect' first.");

        if (context.Session.RootPath is null || context.Session.LocalPath is null)
            throw new InvalidOperationException("Invalid session state.");

        if (context.Input.Parameters.Count < 1)
            throw new ArgumentException("Usage: file delete [Path]");

        string inputPath = context.Input.Parameters[0];

        string absolute = _pathResolver.ResolvePath(
            context.Session.RootPath,
            context.Session.LocalPath,
            inputPath);

        if (!context.Session.FileSystem.Exists(absolute))
            throw new FileNotFoundException("File or directory does not exist.");

        context.Session.FileSystem.Delete(absolute);

        context.Output.WriteLine("Deleted: " + inputPath);
    }
}