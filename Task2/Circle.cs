public class Circle : Shape
{
    private double radius;
    public Circle(string color, double radius)
        : base(color)
    {
        this.radius = radius;
    }
    public double GetArea()
    {
        return Math.PI * radius * radius;
    }
    public double GetPerimeter()
    {
        return 2 * Math.PI * radius;
    }
}