package nikita.lab4.oop.inheritance.agregation;

public class Gun {
    private final int calibre;
    private final int fireRate;

    public Gun(int calibre, int fireRate) {
        this.calibre = calibre;
        this.fireRate = fireRate;
    }

    public int getCalibre() {
        return calibre;
    }

    public int getFireRate() {
        return fireRate;
    }
}
