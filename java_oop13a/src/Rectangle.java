public record Rectangle(double width, double height) implements IShaper {

    @Override
    public double area() {
        return width * height;
    }

    @Override
    public double perimeter() {
        return 2 * (width + height);
    }

    @Override
    public void info() {
        System.out.printf("Rectangle - Width: %.2f, Height: %.2f, Area: %.2f, Perimeter: %.2f\n", width, height, area(), perimeter());
    }
}
