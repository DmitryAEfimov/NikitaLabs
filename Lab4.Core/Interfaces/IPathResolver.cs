namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public interface IPathResolver
{
    string ResolvePath(string rootPath, string currentLocalPath, string path);
}
