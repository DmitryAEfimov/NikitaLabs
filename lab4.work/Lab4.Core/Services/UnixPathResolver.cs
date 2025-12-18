using System;
using System.Collections.Generic;
using System.Linq;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services;

public class UnixPathResolver : IPathResolver
{
    public string ResolvePath(
        string rootPath,
        string currentLocalPath,
        string path)
    {
        var parts = new Stack<string>();

        if (!string.IsNullOrEmpty(path) && path.StartsWith('/'))
        {
        }
        else
        {
            foreach (var part in currentLocalPath.Split('/', StringSplitOptions.RemoveEmptyEntries))
                parts.Push(part);
        }

        foreach (var part in path!.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            switch (part)
            {
                case ".":
                    continue;
                case ".." when parts.Count == 0:
                    throw new InvalidOperationException("Exit out of root of connection");
                case "..":
                    parts.Pop();
                    break;
                default:
                    parts.Push(part);
                    break;
            }
        }

        return rootPath + "/" + string.Join("/", parts.Reverse());
    }
}