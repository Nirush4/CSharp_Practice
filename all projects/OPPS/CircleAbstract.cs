namespace OPPS;
public class CircleAbstract : ShapeAbstract
{
    public override void DrawShape()
    {
       Console.WriteLine("We are drawing a circle");
    }

    public double AreaOfCircle(int radius)
    {
        return 3.14 * radius * radius;
    }

}