public class Circle
{
    public double Radius { get; set; }

    private double Pi = 3.15;
    public Circle(double radius)
    {
        Radius = radius;
    }

    public double GetArea()
    {
        return Pi * Radius * Radius;
    }

}