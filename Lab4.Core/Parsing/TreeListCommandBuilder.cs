using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public sealed class TreeListCommandBuilder
{
    private readonly IPathResolver _resolver;
    private readonly TreePrintConfig _config;

    public TreeListCommandBuilder(IPathResolver resolver, TreePrintConfig config)
    {
        _resolver = resolver;
        _config = config;
    }

    public int Depth { get; private set; }

    public void SetDepth(int depth) => Depth = depth;

    public TreeListCommand Build()
    {
        return new TreeListCommand(_resolver, Depth, _config);
    }
}