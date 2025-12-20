using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services;

public sealed class DirectoryNode : IFileSystemNode
{
    private readonly IFileSystem _fs;

    public DirectoryNode(IFileSystem fs, string absolutePath)
    {
        _fs = fs;
        AbsolutePath = absolutePath;
        Name = Path.GetFileName(absolutePath.TrimEnd('/', '\\'));
        if (string.IsNullOrEmpty(Name)) Name = absolutePath;
    }

    public string AbsolutePath { get; }

    public string Name { get; }

    public IEnumerable<IFileSystemNode> Children()
    {
        foreach (string entry in _fs.Enumerate(AbsolutePath))
        {
            if (_fs.IsDirectory(entry))
                yield return new DirectoryNode(_fs, entry);
            else
                yield return new FileNode(entry);
        }
    }

    public void Accept(IFileSystemNodeVisitor visitor) => visitor.VisitDirectory(this);
}