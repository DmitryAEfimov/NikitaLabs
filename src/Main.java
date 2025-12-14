import nikita.lab4.oop.lambda.ConnectCommand;
import nikita.lab4.oop.lambda.Mode;
import nikita.lab4.oop.obj.Invoker;
import nikita.lab4.oop.obj.Structure;
import nikita.lab4.oop.polimorf.ExecutionLogger;
import nikita.lab4.oop.polimorf.Executor;
import nikita.lab4.oop.polimorf.Fingerprint;

import java.util.List;

public class Main {
    public static void main(String[] args) {
        // objectExample();
        // encapsulateExample();
         polimorfExample();

    }

    private static void objectExample() {
        var structure1 = new Structure();
        var structure2 = new Structure();
        var structures = List.of(structure1, structure2);
        var invoker = new Invoker(structures);
        invoker.run();
    }

    private static void encapsulateExample() {

    }

    private static void polimorfExample() {
        var executor = new Executor();
        executor.run(new ExecutionLogger());
        System.out.println("===");
        executor.run(new Fingerprint("state1"));
        System.out.println("===");
    }

    static void initRegistry() {
        registry.add("CreateCommand", args -> new ConnectCommand((String) args[0], (Mode) args[1])        ;
        registry.add("DisconnectCommand", args -> new ConnectCommand((String) args[0], (Mode) args[1]);
        registry.add("CopyCommand", args -> new ConnectCommand((String) args[0], (Mode) args[1])
    }
}