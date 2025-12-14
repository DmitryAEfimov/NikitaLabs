package nikita.lab4.oop.inheritance.composition;

public class Missle implements IMovable {
    private final int speed;
    private long currentTime;
    private int position;

    public Missle(int speed) {
        this.speed = speed;
        this.currentTime = System.currentTimeMillis();
    }

    @Override
    public void move() {
        var now = System.currentTimeMillis();
        position += (int) (speed * (now - currentTime));
        currentTime = now;
    }
}
