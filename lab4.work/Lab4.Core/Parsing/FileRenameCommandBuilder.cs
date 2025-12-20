using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public sealed class FileRenameCommandBuilder
{
    private readonly IPathResolver _resolver;

    public FileRenameCommandBuilder(IPathResolver resolver)
    {
        _resolver = resolver;
    }

    public string? Path { get; private set; } = null;

    public string? NewName { get; private set; } = null;

    public void SetPath(string path) => Path = path;

    public void SetNewName(string newName) => NewName = newName;

    public FileRenameCommand Build()
    {
        return new FileRenameCommand(_resolver, Path, NewName);
    }
}
