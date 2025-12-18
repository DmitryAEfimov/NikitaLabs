using System;
using System.Collections.Generic;
using System.IO;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services;

public class LocalFileSystem : IFileSystem
{
    public bool Exists(string absolutePath) =>
        File.Exists(absolutePath) || Directory.Exists(absolutePath);

    public bool IsDirectory(string absolutePath) =>
        Directory.Exists(absolutePath);

    public IEnumerable<string> Enumerate(string absolutePath) =>
        Directory.EnumerateFileSystemEntries(absolutePath);

    public void Move(string sourceAbsolutePath, string destDirectoryAbsolutePath)
    {
        var name = Path.GetFileName(sourceAbsolutePath);
        var destPath = Path.Combine(destDirectoryAbsolutePath, name);

        if (File.Exists(destPath))
            throw new IOException("Name collision");

        File.Move(sourceAbsolutePath, destPath);
    }

    public void Copy(string sourceAbsolutePath, string destDirectoryAbsolutePath)
    {
        var name = Path.GetFileName(sourceAbsolutePath);
        var destPath = Path.Combine(destDirectoryAbsolutePath, name);

        if (File.Exists(destPath))
            throw new IOException("Name collision");

        File.Copy(sourceAbsolutePath, destPath);
    }

    public void Delete(string absolutePath)
    {
        if (File.Exists(absolutePath))
        {
            File.Delete(absolutePath);
            return;
        }

        if (!Directory.Exists(absolutePath)) throw new FileNotFoundException("File or directory does not exist.");
        Directory.Delete(absolutePath);
    }

    public void Rename(string absolutePath, string newName)
    {
        if (newName.Contains('/', StringComparison.Ordinal) ||
            newName.Contains('\\', StringComparison.Ordinal))
        {
            throw new ArgumentException("New name must not contain path separators.");
        }

        string dir = Path.GetDirectoryName(absolutePath) ?? throw new IOException("Invalid Path");
        string destPath = Path.Combine(dir, newName);

        if (File.Exists(destPath))
            throw new IOException("Name collision");

        File.Move(absolutePath, destPath);
    }

    public void ReadFile(string absolutePath, IFileOutput output)
    {
        using var reader = new StreamReader(absolutePath);
        while (reader.ReadLine() is { } line)
            output.WriteLine(line);
    }
}