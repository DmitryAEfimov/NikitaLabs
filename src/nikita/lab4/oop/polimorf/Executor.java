package nikita.lab4.oop.polimorf;

import java.util.Map;

public class Executor {
    public void run(ICommand cmd) {
        cmd.execute();
        Map.of("Unix", "ls", "Windows", "gfdfg");
    }
}