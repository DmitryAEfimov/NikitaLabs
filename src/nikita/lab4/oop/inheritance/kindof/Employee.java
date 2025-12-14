package nikita.lab4.oop.inheritance.kindof;

public abstract class Employee {
    private final String name;
    private final String position;
    protected int grade;

    public Employee(String name, String position) {
        this.name = name;
        this.position = position;
    }

    protected abstract void calcGrade(int value);

    public String getName() {
        return name;
    }

    public String getPosition() {
        return position;
    }

    public int getGrade() {
        return grade;
    }
}
