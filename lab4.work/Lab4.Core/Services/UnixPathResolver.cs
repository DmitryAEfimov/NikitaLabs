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
            foreach (string part in currentLocalPath.Split('/', StringSplitOptions.RemoveEmptyEntries))
                parts.Push(part);
        }

        foreach (string part in path.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (part == ".") continue;
            if (part == "..")
            {
                if (parts.Count == 0)
                    throw new InvalidOperationException("Exit out of root of connection");
                parts.Pop();
            }
            else
            {
                parts.Push(part);
            }
        }

        return rootPath + "/" + string.Join("/", parts.Reverse());
    }
}