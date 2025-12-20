namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public interface IFileSystemNode
{
    void Accept(IFileSystemNodeVisitor visitor);
}