using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public sealed class FileDeleteCommandBuilder
{
    private readonly IPathResolver _resolver;

    public FileDeleteCommandBuilder(IPathResolver resolver)
    {
        _resolver = resolver;
    }

    public string? Path { get; private set; } = null;

    public void SetPath(string path) => Path = path;

    public FileDeleteCommand Build()
    {
        return new FileDeleteCommand(_resolver, Path);
    }
}