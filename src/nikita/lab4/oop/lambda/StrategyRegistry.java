package nikita.lab4.oop.lambda;

import nikita.lab4.oop.polimorf.ICommand;

import java.util.Map;
import java.util.function.Function;

public class StrategyRegistry {
    private Map<String, Function<Object[], ICommand>> registry;

    public void addCommand(String name, Function<Object[], ICommand> strategy) {
        registry.put(name, strategy);
    }

    public Function<Object[], ICommand> getStrategy(String name) {
        return registry.get(name);
    }
}
