using System.IO;
using System.Linq;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services;

public class TreePrinter(TreePrintConfig config)
{
    public void Print(
        IFileSystem fileSystem,
        IPrintable rootPath,
        IOutput output,
        int maxDepth)
    {
        
        output.WriteLine(GetName(rootPath));

        rootPath.Print(); // команда Print рекурсивно вызывается в потомках, здесь уже рекурсия становится не нужна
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

        // это унести в PrintableDirectory
        for (int i = 0; i < entries.Count; i++)
        {
            bool isLast = i == entries.Count - 1;
            string entry = entries[i];

            string branch = isLast ? config.LastBranch : config.Branch;
            output.WriteLine(prefix + branch + GetName(entry));

            string nextPrefix = prefix + (isLast ? config.Indent : config.Vertical);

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