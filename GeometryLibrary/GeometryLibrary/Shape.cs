namespace GeometryLibrary.Shape;

public abstract class Shape : IComparable<Shape>
{
    public abstract double SurfaceArea();

    public abstract double Volume();

    public struct Point3D
{
    public double X;
    public double Y;
    public double Z;

    public Point3D(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }
}

    // Compare Shapes using ICompare
    public int CompareTo(Shape? other)
    {
        if (other == null) return 1;

        // Compare by volume
        return this.Volume().CompareTo(other.Volume());
    }

    
    public static CompositeShape operator +(Shape a, Shape b)
    {
        CompositeShape result = new CompositeShape();

        // If a is already CompositeShape -> unpack it, so the index doesn't turn out negative
        if (a is CompositeShape compA)
        {
            foreach (var s in compA.GetShapes())
                result.AddShape(s);
        }
        else
        {
            result.AddShape(a);
        }

        // Same for b
        if (b is CompositeShape compB)
        {
            foreach (var s in compB.GetShapes())
                result.AddShape(s);
        }
        else
        {
            result.AddShape(b);
        }

        return result;
}
    
}