public record Circle(double radius) implements IShaper{

    @Override
    public double area() {
        return Math.PI * Math.pow(radius, 2 );
    }

    @Override
    public double perimeter() {
        return 2 * Math.PI * radius;
    }

    @Override
    public void info() {
        System.out.printf("Circle - Radius: %.2f, Area: %.2f, Perimeter: %.2f\n", radius, area(), perimeter());
    }
}
