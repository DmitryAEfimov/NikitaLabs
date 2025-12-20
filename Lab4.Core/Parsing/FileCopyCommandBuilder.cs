using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public sealed class FileCopyCommandBuilder
{
    private readonly IPathResolver _resolver;

    public FileCopyCommandBuilder(IPathResolver resolver)
    {
        _resolver = resolver;
    }

    public string? SourcePath { get; private set; } = null;

    public string? DestinationPath { get; private set; } = null;

    public void SetSourcePath(string sourcePath) => SourcePath = sourcePath;

    public void SetDestinationPath(string destinationPath) => DestinationPath = destinationPath;

    public FileCopyCommand Build()
    {
        return new FileCopyCommand(_resolver, SourcePath, DestinationPath);
    }
}