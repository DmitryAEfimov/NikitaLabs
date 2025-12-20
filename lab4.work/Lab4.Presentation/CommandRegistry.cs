using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public class CommandRegistry
{
    private readonly Dictionary<string, ICommand> _rootCommands;
    private readonly Dictionary<(string Group, string Name), ICommand> _groupCommands;

    public CommandRegistry(IEnumerable<ICommand> commands)
    {
        _rootCommands = new Dictionary<string, ICommand>(StringComparer.Ordinal);
        _groupCommands = new Dictionary<(string Group, string Name), ICommand>();

        foreach (ICommand cmd in commands)
        {
            string[] parts = cmd.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 1)
            {
                _rootCommands[parts[0]] = cmd;
            }
            else if (parts.Length == 2)
            {
                _groupCommands[(parts[0], parts[1])] = cmd;
            }
            else
            {
                throw new InvalidOperationException($"Unsupported command name format: '{cmd.Name}'. Use 'name' or 'group name'.");
            }
        }
    }

    public ICommand Resolve(string group, string name)
    {
        if (string.IsNullOrEmpty(group))
        {
            if (_rootCommands.TryGetValue(name, out ICommand? cmd))
                return cmd;

            throw new InvalidOperationException($"Unknown command: {name}");
        }

        if (_groupCommands.TryGetValue((group, name), out ICommand? groupedCmd))
            return groupedCmd;

        throw new InvalidOperationException($"Unknown command: {group} {name}");
    }
}