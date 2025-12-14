package nikita.lab4.oop.lambda;

import nikita.lab4.oop.polimorf.ICommand;

public class ConnectCommand implements ICommand {
    private String address;
    private Mode mode;

    public ConnectCommand(String address, Mode mode) {
        this.address = address;
        this.mode = mode;
    }

    @Override
    public void execute() {
        // команда ОС для коннекта
    }
}
