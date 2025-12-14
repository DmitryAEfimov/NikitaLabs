package nikita.lab4.oop.obj;

import java.util.UUID;

public class Structure {
    //Идентичность
    private final UUID identity;

    // Состояние
    private int invokeCnt;

    public Structure() {
        this.identity = UUID.randomUUID();
    }

    // Поведение
    public void invoke() {
        invokeCnt++;
    }

    public int getStatistic() {
        return invokeCnt;
    }

    public UUID getIdentity() {
        return identity;
    }
}
