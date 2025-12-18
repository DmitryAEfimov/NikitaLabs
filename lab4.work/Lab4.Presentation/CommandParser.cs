using System.ComponentModel.DataAnnotations;
using System.Windows.Input;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public class CommandParser(string input): ICommand
{
    public void Execute()
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Empty command line.");

        var tokens = Tokenize(input);

        if (tokens.Count == 0)
            throw new ArgumentException("Empty command line.");

        /* от этого избавляемся
            См. holst
        */
        // var group = string.Empty;
        // string name;
        // int idx;

        // if (tokens[0] is "tree" or "file")
        // {
        //     if (tokens.Count < 2)
        //         throw new ArgumentException("Incomplete command.");
        //
        //     group = tokens[0];
        //     name = tokens[1];
        //     idx = 2;
        // }
        // else
        // {
        //     name = tokens[0];
        //     idx = 1;
        // }

        var commandKey = "";
        for (int i = 0; i < tokens.Count; i++)
        {
            commandKey += tokens[i];
            var command = AppContext.Resolve<ICommand>(commandKey);
            if (command == null)
            {
                commandKey += "/";
            }
            else
            {
                parseRestOfString(tokens, i+1);
            }
        }
        
        // все, что ниже и есть parseRestOfString
        var parameters = new List<string>();
        var flags = new Dictionary<string, string?>(StringComparer.Ordinal);

        while (idx < tokens.Count)
        {
            var token = tokens[idx];

            if (token.StartsWith(new string(['-']), StringComparison.Ordinal))
            {
                string? flagValue = null;
                if (idx + 1 < tokens.Count && !tokens[idx + 1].StartsWith(new string(['-']), StringComparison.Ordinal))
                {
                    flagValue = tokens[idx + 1];
                    idx += 2;
                }
                else
                {
                    idx += 1;
                }

                flags[token] = flagValue;
            }
            else
            {
                parameters.Add(token);
                idx += 1;
            }
        }
        // здесь parseRestOfString кончается
        

        /* ICommand ничего не возвращает в Execute, поэтому помещаешь команду в синглтон, а в Program.cs по ParsedCommand достаешь*/
        
        AppContext.Register<ICommand>("ParsedCommand", new ParsedCommand
        {
            Group = group,
            Name = name,
            Parameters = parameters,
            Flags = flags,
        });
    }

    private static List<string> Tokenize(string input)
    {
        var result = new List<string>();
        var current = new System.Text.StringBuilder();
        var inQuotes = false;

        foreach (var c in input)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (!inQuotes && char.IsWhiteSpace(c))
            {
                if (current.Length > 0)
                {
                    result.Add(current.ToString());
                    current.Clear();
                }

                continue;
            }

            current.Append(c);
        }

        if (inQuotes)
            throw new ArgumentException("Unclosed quote in command line.");

        if (current.Length > 0)
            result.Add(current.ToString());

        return result;
    }
}