package nikita.lab4.oop.polimorf;

public class ExecutionLogger implements ICommand {
    @Override
    public void execute() {
        System.out.println("Command1 successfully completed");
    }
}
