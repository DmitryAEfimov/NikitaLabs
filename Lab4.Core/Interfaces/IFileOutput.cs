namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

public interface IFileOutput
{
    void Write(string chunk);

    void WriteLine(string line);
}