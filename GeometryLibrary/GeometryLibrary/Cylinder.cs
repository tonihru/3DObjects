namespace GeometryLibrary.Shape;
public class Cylinder : Shape
{
    public double Radius { get; set; }
    public double Height { get; set; }

    // Default (random) constructor
    public Cylinder()
    {
        Random r = new Random();
        Radius = r.Next(1, 10);
        Height = r.Next(1, 20);
    }

    // Copy constructor
    public Cylinder(Cylinder other)
    {
        Radius = other.Radius;
        Height = other.Height;
    }

    public override double SurfaceArea()
    {
        return 2 * Math.PI * Radius * (Radius + Height);
    }

    public override double Volume()
    {
        return Math.PI * Radius * Radius * Height;
    }
}