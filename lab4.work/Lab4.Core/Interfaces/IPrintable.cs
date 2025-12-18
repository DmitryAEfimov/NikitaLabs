using System.Collections.Generic;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public interface IPrintable
{
    void Print();
    bool IsLeaf();
    List<IPrintable> Children { get; }
}