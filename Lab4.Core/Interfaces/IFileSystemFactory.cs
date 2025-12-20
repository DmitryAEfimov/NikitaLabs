namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public interface IFileSystemFactory
{
    IFileSystem Create(string mode);
}