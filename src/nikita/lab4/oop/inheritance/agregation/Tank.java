package nikita.lab4.oop.inheritance.agregation;

public class Tank {
    private final int speed;
    private final int weight;
    private final Gun armament;

    public Tank(int speed, int weight, Gun armament) {
        this.speed = speed;
        this.weight = weight;
        this.armament = armament;
    }

    public int getSpeed() {
        return speed;
    }

    public int getWeight() {
        return weight;
    }

    public Gun getArmament() {
        return armament;
    }
}
