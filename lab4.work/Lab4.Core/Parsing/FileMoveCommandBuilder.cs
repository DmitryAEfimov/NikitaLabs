using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public sealed class FileMoveCommandBuilder
{
    private readonly IPathResolver _resolver;

    public FileMoveCommandBuilder(IPathResolver resolver)
    {
        _resolver = resolver;
    }

    public string? SourcePath { get; private set; } = null;

    public string? DestinationPath { get; private set; } = null;

    public void SetSourcePath(string sourcePath) => SourcePath = sourcePath;

    public void SetDestinationPath(string destinationPath) => DestinationPath = destinationPath;

    public FileMoveCommand Build()
    {
        return new FileMoveCommand(_resolver, SourcePath, DestinationPath);
    }
}