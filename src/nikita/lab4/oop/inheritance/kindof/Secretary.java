package nikita.lab4.oop.inheritance.kindof;

public class Secretary extends Employee {
    private final int typeSpeed;

    public Secretary(String name, String position, int typeSpeed) {
        super(name, position);
        this.typeSpeed = typeSpeed;
        calcGrade(typeSpeed);
    }

    @Override
    protected void calcGrade(int typeSpeed) {
        if (typeSpeed < 100) {
            grade = 1;
        } else if (typeSpeed < 200) {
            grade = 2;
        } else {
            grade = 3;
        }
    }

    public int getTypeSpeed() {
        return typeSpeed;
    }
}
