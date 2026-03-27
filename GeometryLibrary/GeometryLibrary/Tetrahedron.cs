namespace GeometryLibrary.Shape;

public class Tetrahedron : Shape
{
    public Point3D V1;
    public Point3D V2;
    public Point3D V3;
    public Point3D V4;

    // Default constructor (random)
    public Tetrahedron()
    {
        Random r = new Random();
        V1 = new Point3D(r.Next(0, 10), r.Next(0, 10), r.Next(0, 10));
        V2 = new Point3D(r.Next(0, 10), r.Next(0, 10), r.Next(0, 10));
        V3 = new Point3D(r.Next(0, 10), r.Next(0, 10), r.Next(0, 10));
        V4 = new Point3D(r.Next(0, 10), r.Next(0, 10), r.Next(0, 10));
    }

    // Copy constructor
    public Tetrahedron(Tetrahedron other)
    {
        V1 = other.V1;
        V2 = other.V2;
        V3 = other.V3;
        V4 = other.V4;
    }

    // Centroid
    public Point3D Centroid()
    {
        double x = (V1.X + V2.X + V3.X + V4.X) / 4;
        double y = (V1.Y + V2.Y + V3.Y + V4.Y) / 4;
        double z = (V1.Z + V2.Z + V3.Z + V4.Z) / 4;

        return new Point3D(x, y, z);
    }

    // Surface Area
    public override double SurfaceArea()
    {
        return TriangleArea(V1, V2, V3) +
               TriangleArea(V1, V2, V4) +
               TriangleArea(V1, V3, V4) +
               TriangleArea(V2, V3, V4);
    }

    // Volume
    public override double Volume()
    {
        double v =
            V1.X * (V2.Y * (V3.Z - V4.Z) + V3.Y * (V4.Z - V2.Z) + V4.Y * (V2.Z - V3.Z)) -
            V1.Y * (V2.X * (V3.Z - V4.Z) + V3.X * (V4.Z - V2.Z) + V4.X * (V2.Z - V3.Z)) +
            V1.Z * (V2.X * (V3.Y - V4.Y) + V3.X * (V4.Y - V2.Y) + V4.X * (V2.Y - V3.Y));

        return Math.Abs(v) / 6.0;
    }

    // Helper: triangle area to calculate SurfaceArea()
    private double TriangleArea(Point3D a, Point3D b, Point3D c)
    {
        double abx = b.X - a.X;
        double aby = b.Y - a.Y;
        double abz = b.Z - a.Z;

        double acx = c.X - a.X;
        double acy = c.Y - a.Y;
        double acz = c.Z - a.Z;

        double cx = aby * acz - abz * acy;
        double cy = abz * acx - abx * acz;
        double cz = abx * acy - aby * acx;

        double magnitude = Math.Sqrt(cx * cx + cy * cy + cz * cz);

        return 0.5 * magnitude;
    }

    // Override ==
    public static bool operator ==(Tetrahedron a, Tetrahedron b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;

        return a.V1.Equals(b.V1) &&
               a.V2.Equals(b.V2) &&
               a.V3.Equals(b.V3) &&
               a.V4.Equals(b.V4);
    }

    public static bool operator !=(Tetrahedron a, Tetrahedron b)
    {
        return !(a == b);
    }

    public override bool Equals(object? obj)
    {
        if (obj is Tetrahedron t)
            return this == t;
        
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(V1, V2, V3, V4);
    }
}