using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public sealed class TreeGotoCommandBuilder
{
    private readonly IPathResolver _resolver;

    public TreeGotoCommandBuilder(IPathResolver resolver)
    {
        _resolver = resolver;
    }

    public string? Path { get; private set; } = null;

    public void SetPath(string path) => Path = path;

    public TreeGotoCommand Build()
    {
        return new TreeGotoCommand(_resolver, Path);
    }
}