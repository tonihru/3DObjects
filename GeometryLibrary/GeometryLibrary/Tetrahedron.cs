namespace GeometryLibrary.Shape;

public class Tetrahedron : Shape
{
    public Point3D V1;
    public Point3D V2;
    public Point3D V3;
    public Point3D V4;

    //Default constructor (random)
    public Tetrahedron()
    {
        Random r = new Random();
        V1 = new Point3D(Math.Round(r.NextDouble() * 10, 2),
                         Math.Round(r.NextDouble() * 10, 2),
                         Math.Round(r.NextDouble() * 10, 2));

        V2 = new Point3D(Math.Round(r.NextDouble() * 10, 2),
                         Math.Round(r.NextDouble() * 10, 2),
                         Math.Round(r.NextDouble() * 10, 2));

        V3 = new Point3D(Math.Round(r.NextDouble() * 10, 2),
                         Math.Round(r.NextDouble() * 10, 2),
                         Math.Round(r.NextDouble() * 10, 2));

        V4 = new Point3D(Math.Round(r.NextDouble() * 10, 2),
                         Math.Round(r.NextDouble() * 10, 2),
                         Math.Round(r.NextDouble() * 10, 2));
    }

    //Copy constructor
    public Tetrahedron(Tetrahedron other)
    {
        V1 = other.V1;
        V2 = other.V2;
        V3 = other.V3;
        V4 = other.V4;
    }

    //Methods
    public Point3D Centroid()
    {
        return new Point3D(
            (V1.X + V2.X + V3.X + V4.X) / 4,
            (V1.Y + V2.Y + V3.Y + V4.Y) / 4,
            (V1.Z + V2.Z + V3.Z + V4.Z) / 4);
    }

    public override double SurfaceArea()
    {
        return TriangleArea(V1, V2, V3) +
               TriangleArea(V1, V2, V4) +
               TriangleArea(V1, V3, V4) +
               TriangleArea(V2, V3, V4);
    }

    public override double Volume()
    {
        double v =
            V1.X * (V2.Y * (V3.Z - V4.Z) + V3.Y * (V4.Z - V2.Z) + V4.Y * (V2.Z - V3.Z)) -
            V1.Y * (V2.X * (V3.Z - V4.Z) + V3.X * (V4.Z - V2.Z) + V4.X * (V2.Z - V3.Z)) +
            V1.Z * (V2.X * (V3.Y - V4.Y) + V3.X * (V4.Y - V2.Y) + V4.X * (V2.Y - V3.Y));
        return Math.Abs(v) / 6.0;
    }

    private double TriangleArea(Point3D a, Point3D b, Point3D c)
    {
        double abx = b.X - a.X, aby = b.Y - a.Y, abz = b.Z - a.Z;
        double acx = c.X - a.X, acy = c.Y - a.Y, acz = c.Z - a.Z;
        double cx = aby * acz - abz * acy;
        double cy = abz * acx - abx * acz;
        double cz = abx * acy - aby * acx;
        return 0.5 * Math.Sqrt(cx * cx + cy * cy + cz * cz);
    }

    public override string ToString()
    {
        var c = Centroid();
        return $"Tetrahedron | " +
               $"A:({V1.X:F2}, {V1.Y:F2}, {V1.Z:F2}) " +
               $"B:({V2.X:F2}, {V2.Y:F2}, {V2.Z:F2}) " +
               $"C:({V3.X:F2}, {V3.Y:F2}, {V3.Z:F2}) " +
               $"D:({V4.X:F2}, {V4.Y:F2}, {V4.Z:F2}) | " +
               $"SurfaceArea: {SurfaceArea():F2}, Volume: {Volume():F2}";
    }

    public static bool operator ==(Tetrahedron a, Tetrahedron b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.V1.Equals(b.V1) && a.V2.Equals(b.V2) &&
               a.V3.Equals(b.V3) && a.V4.Equals(b.V4);
    }

    public static bool operator !=(Tetrahedron a, Tetrahedron b) => !(a == b);

    public override bool Equals(object? obj) => obj is Tetrahedron t && this == t;

    public override int GetHashCode() => HashCode.Combine(V1, V2, V3, V4);
}