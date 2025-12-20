using Itmo.ObjectOrientedProgramming.Lab4.Core.Services;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public interface IFileSystemNodeVisitor
{
    void VisitFile(FileNode file);

    void VisitDirectory(DirectoryNode directory);
}