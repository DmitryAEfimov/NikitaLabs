using System;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class SessionContext
{
    public IFileSystem? FileSystem { get; private set; }

    public string? RootPath { get; private set; }

    public string? LocalPath { get; private set; }

    public bool IsConnected => FileSystem != null;

    public void Connect(IFileSystem fs, string rootPath)
    {
        FileSystem = fs ?? throw new ArgumentNullException(nameof(fs));
        RootPath = rootPath ?? throw new ArgumentNullException(nameof(rootPath));
        LocalPath = string.Empty;
    }

    public void Disconnect()
    {
        FileSystem = null;
        RootPath = null;
        LocalPath = null;
    }

    public void SetLocalPath(string localPath)
    {
        LocalPath = localPath;
    }
}