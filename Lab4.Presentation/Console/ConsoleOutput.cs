using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Console;

public class ConsoleOutput : IOutput
{
    public void WriteLine(string line) => System.Console.WriteLine(line);
}