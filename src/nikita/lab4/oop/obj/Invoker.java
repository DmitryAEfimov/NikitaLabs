package nikita.lab4.oop.obj;

import java.util.List;
import java.util.Random;

public class Invoker {
    private static final String PRINT_RESULT_MESSAGE = "object: [id=%s; invokationCnt: %d]\n";
    private final List<Structure> objects;
    private final Random rnd = new Random(System.currentTimeMillis());

    public Invoker(List<Structure> objects) {
        this.objects = objects;
    }

    public void run() {
        for (var structure : objects) {
            int invokeCnt = rnd.nextInt(10);
            while (invokeCnt > 0) {
                structure.invoke();
                invokeCnt--;
            }
            System.out.printf(PRINT_RESULT_MESSAGE, structure.getIdentity(), structure.getStatistic());
        }
    }
}
