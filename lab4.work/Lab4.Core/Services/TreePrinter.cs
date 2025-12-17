using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services;

public class TreePrinter
{
    private readonly TreePrintConfig _config;

    public TreePrinter(TreePrintConfig config)
    {
        _config = config;
    }

    public void Print(
        IFileSystem fileSystem,
        string rootPath,
        IOutput output,
        int maxDepth)
    {
        output.WriteLine(GetName(rootPath));

        PrintRecursive(
            fileSystem,
            rootPath,
            output,
            maxDepth,
            1,
            string.Empty);
    }

    private static string GetName(string path) =>
            Path.GetFileName(path.TrimEnd('/', '\\'));

    private void PrintRecursive(
        IFileSystem fs,
        string path,
        IOutput output,
        int maxDepth,
        int currentDepth,
        string prefix)
    {
        if (currentDepth > maxDepth)
            return;

        if (!fs.IsDirectory(path))
            return;

        var entries = fs.Enumerate(path).ToList();

        for (int i = 0; i < entries.Count; i++)
        {
            bool isLast = i == entries.Count - 1;
            string entry = entries[i];

            string branch = isLast ? _config.LastBranch : _config.Branch;
            output.WriteLine(prefix + branch + GetName(entry));

            string nextPrefix = prefix + (isLast ? _config.Indent : _config.Vertical);

            PrintRecursive(
                fs,
                entry,
                output,
                maxDepth,
                currentDepth + 1,
                nextPrefix);
        }
    }
}