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

        foreach (var cmd in commands)
        {
            var parts = cmd.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            switch (parts.Length)
            {
                case 1:
                    _rootCommands[parts[0]] = cmd;
                    break;
                case 2:
                    _groupCommands[(parts[0], parts[1])] = cmd;
                    break;
                default:
                    throw new InvalidOperationException($"Unsupported command name format: '{cmd.Name}'. Use 'name' or 'group name'.");
            }
        }
    }

    public ICommand Resolve(string group, string name)
    {
        if (string.IsNullOrEmpty(group))
        {
            return _rootCommands.TryGetValue(name, out var cmd) ? cmd : throw new InvalidOperationException($"Unknown command: {name}");
        }

        return _groupCommands.TryGetValue((group, name), out var groupedCmd) ? groupedCmd : throw new InvalidOperationException($"Unknown command: {group} {name}");
    }
}