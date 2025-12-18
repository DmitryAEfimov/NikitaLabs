using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Factories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Singleton;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Console;

#pragma warning disable CA1859
var session = new SessionContext();

IOutput output = new ConsoleOutput();
IFileOutput fileOutput = new ConsoleFileOutput();

IFileSystemFactory fileSystemFactory = new FileSystemFactory();
IPathResolver pathResolver = new UnixPathResolver();

ICommand[] commands =
[
    new ConnectCommand(fileSystemFactory),
    new DisconnectCommand(),
    new TreeGotoCommand(pathResolver),
    new TreeListCommand(pathResolver),
    new FileShowCommand(pathResolver, fileOutput),
    new FileDeleteCommand(pathResolver),
    new FileRenameCommand(pathResolver),
    new FileMoveCommand(pathResolver),
    new FileCopyCommand(pathResolver)
];

AppContainer.Register<>("tree/goto", (obj[] args) => new TreeGotoCommand(pathResolver);

var registry = new CommandRegistry(commands);
var parser = new CommandParser();

output.WriteLine("File System CLI started.");
output.WriteLine("Available: connect [Address] [-m Mode], disconnect");
output.WriteLine("Press Ctrl+C to exit.");

while (true)
{
    Console.Write("> ");
    var line = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(line))
        continue;
    //
    // try
    // {
    //     var parsed = parser.Parse(line);
    //
    //     var cmd = registry.Resolve(parsed.Group, parsed.Name);
    //
    //     var ctx = new CommandContext(session, parsed, output);
    //     cmd.Execute(ctx);
    // }
    // catch (Exception ex)
    // {
    //     output.WriteLine("Error: " + ex.Message);
    // }


        try
        {
            var parseCommand = new ParseCommand(line);        
            parseCommand.Execute();
            var parsed = AppContext.Resolve("ParsedCommand");
            var ctx = new CommandContext(session, parsed, output);
            cmd.Execute(ctx);
        }
        catch (Exception ex)
        {
            output.WriteLine("Error: " + ex.Message);
        }
}