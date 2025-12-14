package nikita.lab4.oop.encapsulation;

import java.util.Map;

public class Chart {
    public Map<Item, Integer> items;

    private double getCostWithImplementationDetails() {
        var price = 0d;
        for (var entry : items.entrySet()) {
            var item = entry.getKey();
            var cnt = entry.getValue();
            price += cnt * item.getPrice() * (double) (item.getDiscount() / 100);
        }

        return price;
    }

    private double getCostWithEncapsulatedLogic() {
        var price = 0d;
        for (var entry : items.entrySet()) {
            var item = entry.getKey();
            var cnt = entry.getValue();
            price += cnt * item.getPriceWithDiscount();
        }

        return price;
    }
}
