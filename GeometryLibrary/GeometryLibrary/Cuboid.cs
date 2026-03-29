namespace GeometryLibrary.Shape;

public class Cuboid : Shape
{
    // 8 vertices stored as an array
    public Point3D[] Vertices { get; private set; } = new Point3D[8];

    // Convenience dimensions derived from vertices
    public double Width  => Math.Abs(Vertices[1].X - Vertices[0].X);
    public double Height => Math.Abs(Vertices[4].Y - Vertices[0].Y);
    public double Depth  => Math.Abs(Vertices[3].Z - Vertices[0].Z);

    // Default constructor (random): places cuboid at a random origin with random dimensions
    public Cuboid()
    {
        Random r = new Random();
        double x = Math.Round(r.NextDouble() * 15, 2);
        double y = Math.Round(r.NextDouble() * 15, 2);
        double z = Math.Round(r.NextDouble() * 15, 2);
        double w = Math.Round(r.NextDouble() * 12 + 1, 2); // width  1–13
        double h = Math.Round(r.NextDouble() * 12 + 1, 2); // height 1–13
        double d = Math.Round(r.NextDouble() * 12 + 1, 2); // depth  1–13
        BuildVertices(x, y, z, w, h, d);
    }

    // Explicit constructor
    public Cuboid(double x, double y, double z, double w, double h, double d)
    {
        BuildVertices(x, y, z, w, h, d);
    }

    // Copy constructor
    public Cuboid(Cuboid other)
    {
        Vertices = (Point3D[])other.Vertices.Clone();
    }

    // Build all 8 corners from an origin + dimensions
    private void BuildVertices(double x, double y, double z, double w, double h, double d)
    {
        Vertices = new Point3D[8];
        Vertices[0] = new Point3D(x,     y,     z);
        Vertices[1] = new Point3D(x + w, y,     z);
        Vertices[2] = new Point3D(x + w, y,     z + d);
        Vertices[3] = new Point3D(x,     y,     z + d);
        Vertices[4] = new Point3D(x,     y + h, z);
        Vertices[5] = new Point3D(x + w, y + h, z);
        Vertices[6] = new Point3D(x + w, y + h, z + d);
        Vertices[7] = new Point3D(x,     y + h, z + d);
    }

    public Point3D Centroid()
    {
        double cx = Vertices.Average(v => v.X);
        double cy = Vertices.Average(v => v.Y);
        double cz = Vertices.Average(v => v.Z);
        return new Point3D(cx, cy, cz);
    }

    public override double SurfaceArea()
    {
        double w = Width, h = Height, d = Depth;
        return 2 * (w * h + w * d + h * d);
    }

    public override double Volume()
    {
        return Width * Height * Depth;
    }

    public override string ToString()
    {
        var c = Centroid();
        return $"Cuboid | Centroid:({c.X:F2}, {c.Y:F2}, {c.Z:F2}) " +
               $"W:{Width:F2} H:{Height:F2} D:{Depth:F2} | " +
               $"SurfaceArea: {SurfaceArea():F2}, Volume: {Volume():F2}";
    }

    public static bool operator ==(Cuboid a, Cuboid b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        for (int i = 0; i < 8; i++)
            if (!a.Vertices[i].Equals(b.Vertices[i])) return false;
        return true;
    }

    public static bool operator !=(Cuboid a, Cuboid b) => !(a == b);

    public override bool Equals(object? obj) => obj is Cuboid c && this == c;

    public override int GetHashCode() => HashCode.Combine(
        Vertices[0], Vertices[6]);
}