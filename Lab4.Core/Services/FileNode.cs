using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services;

public sealed class FileNode : IFileSystemNode
{
    public FileNode(string absolutePath)
    {
        AbsolutePath = absolutePath;
        Name = Path.GetFileName(absolutePath);
        if (string.IsNullOrEmpty(Name)) Name = absolutePath;
    }

    public string AbsolutePath { get; }

    public string Name { get; }

    public void Accept(IFileSystemNodeVisitor visitor) => visitor.VisitFile(this);
}