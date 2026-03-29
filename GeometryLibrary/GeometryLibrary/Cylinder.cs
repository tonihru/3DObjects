namespace GeometryLibrary.Shape;

public class Cylinder : Shape
{
    public Point3D Bottom { get; private set; }
    public Point3D Top    { get; private set; }
    public double  Radius { get; private set; }

    // Default constructor (random)
    public Cylinder()
    {
        Random r = new Random();
        double x      = Math.Round(r.NextDouble() * 15, 2);
        double y      = Math.Round(r.NextDouble() * 15, 2);
        double z      = Math.Round(r.NextDouble() * 15, 2);
        double h      = Math.Round(r.NextDouble() * 15 + 1, 2); // height 1–16
        double radius = Math.Round(r.NextDouble() * 4  + 0.5, 2); // radius 0.5–4.5

        Bottom = new Point3D(x, y, z);
        Top    = new Point3D(x, y + h, z); // axis aligned to Y
        Radius = radius;
    }

    // Explicit constructor
    public Cylinder(Point3D bottom, Point3D top, double radius)
    {
        Bottom = bottom;
        Top    = top;
        Radius = radius;
    }

    // Copy constructor
    public Cylinder(Cylinder other)
    {
        Bottom = other.Bottom;
        Top    = other.Top;
        Radius = other.Radius;
    }

    public double Height()
    {
        double dx = Top.X - Bottom.X;
        double dy = Top.Y - Bottom.Y;
        double dz = Top.Z - Bottom.Z;
        return Math.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    public double BottomArea() => Math.PI * Radius * Radius;

    public override double SurfaceArea()
    {
        return 2 * Math.PI * Radius * (Radius + Height());
    }

    public override double Volume()
    {
        return Math.PI * Radius * Radius * Height();
    }

    public override string ToString()
    {
        return $"Cylinder | Bottom:({Bottom.X:F2}, {Bottom.Y:F2}, {Bottom.Z:F2}) " +
               $"Top:({Top.X:F2}, {Top.Y:F2}, {Top.Z:F2}) " +
               $"Radius:{Radius:F2} Height:{Height():F2} | " +
               $"SurfaceArea: {SurfaceArea():F2}, Volume: {Volume():F2}";
    }

    public static bool operator ==(Cylinder a, Cylinder b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Bottom.Equals(b.Bottom) &&
               a.Top.Equals(b.Top) &&
               Math.Abs(a.Radius - b.Radius) < 1e-9;
    }

    public static bool operator !=(Cylinder a, Cylinder b) => !(a == b);

    public override bool Equals(object? obj) => obj is Cylinder c && this == c;

    public override int GetHashCode() => HashCode.Combine(Bottom, Top, Radius);
}