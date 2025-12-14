package nikita.lab4.oop.inheritance.composition;

import java.util.Set;

public class FigterJet implements IMovable, IRotatable {
    private Position position;
    private Vector vector;
    private final Set<Missle> missiles;

    public FigterJet(Position position, Vector vector, Set<Missle> missiles) {
        this.position = position;
        this.vector = vector;
        this.missiles = missiles;
    }

    @Override
    public void move() {
        var projectionX = vector.value()*Math.cos(vector.alfa());
        var projectionY = vector.value()*Math.sin(vector.alfa());

        position = new Position((int) (position.x() + projectionX), (int) (position.y() + projectionY));
    }

    @Override
    public void rotate() {

    }
}
