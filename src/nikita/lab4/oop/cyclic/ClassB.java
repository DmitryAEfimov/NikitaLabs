package nikita.lab4.oop.cyclic;

import java.util.List;

public class ClassB {
    private List<ClassA> aClasses;

    public ClassB(List<ClassA> aClasses) {
        this.aClasses = aClasses;
    }
}
