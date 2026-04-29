public class Shape
{
        private string color;
    public Shape(string color)
    {
        this.color = color;
    }
    public override string ToString()
    {
        return $"Color: {color}";
    }
}