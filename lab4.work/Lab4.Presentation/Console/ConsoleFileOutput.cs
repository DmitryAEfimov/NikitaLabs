using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Console;

public class ConsoleFileOutput : IFileOutput
{
    public void Write(string chunk) => System.Console.Write(chunk);

    public void WriteLine(string line) => System.Console.WriteLine(line);
}