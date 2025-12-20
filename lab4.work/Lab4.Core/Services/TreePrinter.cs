using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services;

public class TreePrinter
{
    private readonly TreePrintConfig _config;

    public TreePrinter(TreePrintConfig config)
    {
        _config = config;
    }

    public void Print(IFileSystemNode root, IOutput output, int maxDepth)
    {
        var visitor = new TreeRenderVisitor(output, _config, maxDepth);
        root.Accept(visitor);
    }
}