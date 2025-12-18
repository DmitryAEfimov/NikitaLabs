using System;
using System.Collections.Generic;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Singleton;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class ParseCommand(string input) : ICommand
{
    public void Execute()
    {
    if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Empty command line.");

    var tokens = Tokenize(input);
    foreach (var token in tokens)
    {
        AppContainer.Resolve<string>(tokens[0]): nil

        AppContainer.Resolve<lambda>(tokens[0] + "/" + tokens[1]): => new TreeGotoCommand()
    }

    if (tokens.Count == 0)
            throw new ArgumentException("Empty command line.");
        var group = string.Empty;
        string name;
        int idx;

        if (tokens[0] is "tree" or "file")
        {
            if (tokens.Count < 2)
                throw new ArgumentException("Incomplete command.");

            group = tokens[0];
            name = tokens[1];
            idx = 2;
        }
        else
        {
            name = tokens[0];
            idx = 1;
        }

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
        
        AppContainer.Register("ParsedCommand", new ParsedCommand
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