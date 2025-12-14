package nikita.lab4.oop.encapsulation;

public class Item {
    private final String name;
    private final int price;
    private final int discount;

    public Item(String name, int price, int discount) {
        this.name = name;
        this.price = price;
        this.discount = discount;
    }

    public String getName() {
        return name;
    }

    public int getPrice() {
        return price;
    }

    public int getDiscount() {
        return discount;
    }

    public double getPriceWithDiscount() {
        return price * (double) discount / 100;
    }
}
