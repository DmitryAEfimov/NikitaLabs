using System.Collections.Generic;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public interface IFileSystem
{
    bool Exists(string absolutePath);

    bool IsDirectory(string absolutePath);

    IEnumerable<string> Enumerate(string absolutePath);

    void Move(string sourceAbsolutePath, string destDirectoryAbsolutePath);

    void Copy(string sourceAbsolutePath, string destDirectoryAbsolutePath);

    void Delete(string absolutePath);

    void Rename(string absolutePath, string newName);

    void ReadFile(string absolutePath, IFileOutput output);
}