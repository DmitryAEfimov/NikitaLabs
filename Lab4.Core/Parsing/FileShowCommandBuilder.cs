using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public sealed class FileShowCommandBuilder
{
    private readonly IPathResolver _resolver;
    private readonly IFileOutput _fileOutput;

    public FileShowCommandBuilder(IPathResolver resolver, IFileOutput fileOutput)
    {
        _resolver = resolver;
        _fileOutput = fileOutput;
    }

    public string? Path { get; private set; } = null;

    public void SetPath(string path) => Path = path;

    public FileShowCommand Build()
    {
        return new FileShowCommand(_resolver, _fileOutput, Path);
    }
}