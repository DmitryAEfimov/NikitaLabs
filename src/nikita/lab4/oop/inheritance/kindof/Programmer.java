package nikita.lab4.oop.inheritance.kindof;

public class Programmer extends Employee {

    public Programmer(String name, String position, int experience) {
        super(name, position);
        calcGrade(experience);
    }

    @Override
    protected void calcGrade(int experience) {
        if (experience < 2) {
            grade = 1;
        } else if (experience < 5) {
            grade = 2;
        } else {
            grade = 3;
        }
    }
}
