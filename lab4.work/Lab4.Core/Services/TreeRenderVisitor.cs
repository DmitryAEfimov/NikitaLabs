using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services;

public sealed class TreeRenderVisitor : IFileSystemNodeVisitor
{
    private readonly IOutput _output;
    private readonly TreePrintConfig _config;
    private readonly int _maxDepth;

    private readonly Stack<(string Prefix, int Depth)> _state = new();

    public TreeRenderVisitor(IOutput output, TreePrintConfig config, int maxDepth)
    {
        _output = output;
        _config = config;
        _maxDepth = maxDepth;
        _state.Push((Prefix: string.Empty, Depth: 1));
    }

    public void VisitFile(FileNode file)
    {
        (string prefix, int _) = _state.Peek();
        _output.WriteLine(prefix + file.Name);
    }

    public void VisitDirectory(DirectoryNode directory)
    {
        (string prefix, int depth) = _state.Peek();
        _output.WriteLine(prefix + directory.Name);

        if (depth >= _maxDepth)
            return;

        var children = directory.Children().ToList();
        for (int i = 0; i < children.Count; i++)
        {
            bool isLast = i == children.Count - 1;

            string branch = isLast ? _config.LastBranch : _config.Branch;
            string nextPrefix = prefix + (isLast ? _config.Indent : _config.Vertical);

            _state.Push((Prefix: nextPrefix, Depth: depth + 1));
            (string Prefix, int Depth) saved = _state.Pop();
            _state.Push((Prefix: prefix + branch, Depth: depth + 1));

            children[i].Accept(this);

            _state.Pop();
            _state.Push(saved);
        }
    }
}