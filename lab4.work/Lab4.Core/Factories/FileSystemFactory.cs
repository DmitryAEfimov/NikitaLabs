using System;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Factories;

public class FileSystemFactory : IFileSystemFactory
{
    public IFileSystem Create(string mode) =>
        mode switch
        {
            "local" => new LocalFileSystem(),
            _ => throw new ArgumentException("This mode does not exist"),
        };
}