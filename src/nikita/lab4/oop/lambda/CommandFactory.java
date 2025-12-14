package nikita.lab4.oop.lambda;

import nikita.lab4.oop.polimorf.ICommand;

public class CommandFactory {
    private final StrategyRegistry registry;

    public CommandFactory(StrategyRegistry registry) {
        this.registry = registry;
    }

    public ICommand create(CommandDescription descr) {
        var concreteStrategy = registry.getStrategy(desr.getName());
        return concreteStrategy.apply(descr.getParamValues());
    }
}
