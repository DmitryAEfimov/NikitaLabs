using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Factories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Console;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

#pragma warning disable CA1859

var session = new SessionContext();

IOutput output = new ConsoleOutput();
IFileOutput fileOutput = new ConsoleFileOutput();

IFileSystemFactory fileSystemFactory = new FileSystemFactory();
IPathResolver pathResolver = new UnixPathResolver();
var treeConfig = new TreePrintConfig();

var tokenizer = new CommandTokenizer();
var pipeline = new CommandParsing();

var builders = new CommandBuilderRegistry();
builders.Register("connect", new ConnectCommandBuilder(fileSystemFactory));
builders.Register("disconnect", new DisconnectCommandBuilder());

builders.Register("tree list", new TreeListCommandBuilder(pathResolver, treeConfig));
builders.Register("tree goto", new TreeGotoCommandBuilder(pathResolver));

builders.Register("file show", new FileShowCommandBuilder(pathResolver, fileOutput));
builders.Register("file delete", new FileDeleteCommandBuilder(pathResolver));
builders.Register("file move", new FileMoveCommandBuilder(pathResolver));
builders.Register("file copy", new FileCopyCommandBuilder(pathResolver));
builders.Register("file rename", new FileRenameCommandBuilder(pathResolver));

output.WriteLine("File System CLI started.");
output.WriteLine("Press Ctrl+C to exit.");

while (true)
{
    Console.Write("> ");
    string? line = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(line))
        continue;

    try
    {
        IReadOnlyList<string> tokens = tokenizer.Tokenize(line);
        RawCommand raw = pipeline.Parse(tokens);

        ICommand cmd = builders.Create(raw.Key, raw.Parameters, raw.Flags);

        var ctx = new CommandContext(session, output);
        cmd.Execute(ctx);
    }
    catch (Exception ex)
    {
        output.WriteLine("Error: " + ex.Message);
    }
}