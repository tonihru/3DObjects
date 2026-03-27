using GeometryLibrary.Shape;

public class CompositeShape : Shape
{
    private List<Shape> shapes = new List<Shape>();

    public void AddShape(Shape s)
    {
        shapes.Add(s);
    }

    public List<Shape> GetShapes()
{
    return shapes;
}

    public int IsIn(Shape s)
    {
        return shapes.IndexOf(s);
    }

    public Shape this[int index]
    {
        get { return shapes[index]; }
        set { shapes[index] = value; }
    }

    public void SortShapes()
    {
        shapes.Sort();
    }

    public override double SurfaceArea()
    {
        return shapes.Sum(s => s.SurfaceArea());
    }

    public override double Volume()
    {
        return shapes.Sum(s => s.Volume());
    }
}
