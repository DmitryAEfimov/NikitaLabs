package nikita.lab4.oop.polimorf;

public class Fingerprint implements ICommand {

    private final String state;
    public Fingerprint(String state) {
        this.state = state;
    }

    @Override
    public void execute() {
        System.out.println("Current state: " + state);
    }
}
