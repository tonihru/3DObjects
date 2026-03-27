namespace GeometryLibrary.Shape;

public class Cuboid : Shape
{
    public double Length { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }

    // Default constructor (random)
    public Cuboid()
    {
        Random r = new Random();
        Length = r.Next(1, 15);
        Width = r.Next(1, 15);
        Height = r.Next(1, 15);
    }

    // Copy constructor
    public Cuboid(Cuboid other)
    {
        Length = other.Length;
        Width = other.Width;
        Height = other.Height;
    }

    public override double SurfaceArea()
    {
        return 2 * (Length * Width + Length * Height + Width * Height);
    }

    public override double Volume()
    {
        return Length * Width * Height;
    }
}