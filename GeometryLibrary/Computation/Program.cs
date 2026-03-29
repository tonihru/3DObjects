using GeometryLibrary.Shape;
namespace Computation;

class Program
{
    //I KNOW this is a THICK Main(), but I wanted it to look nice and readable in the terminal <3
    static void Main()
    {
        // Create shapes
        Shape cyl1 = new Cylinder();
        Shape cub1 = new Cuboid();
        Shape tet1 = new Tetrahedron();

        Console.ForegroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine("===== Individual Shapes =====");
        Console.ResetColor();

        // --- Volume ---
        Console.ForegroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine("--- Volume ---");
        Console.ResetColor();

        Console.WriteLine("Cylinder 1 Volume:    " + cyl1.Volume());
        Console.WriteLine("Cuboid 1 Volume:      " + cub1.Volume());
        Console.WriteLine("Tetrahedron 1 Volume: " + tet1.Volume());

        //Empty line for visual clarity
        Console.WriteLine(" ");

        // --- Surface Area ---
        Console.ForegroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine("--- Surface Area ---");
        Console.ResetColor();

        Console.WriteLine("Cylinder 1 Surface Area:    " + cyl1.SurfaceArea());
        Console.WriteLine("Cuboid 1 Surface Area:      " + cub1.SurfaceArea());
        Console.WriteLine("Tetrahedron 1 Surface Area: " + tet1.SurfaceArea());

        Console.WriteLine(" ");

        // Combine using + operator
        CompositeShape comp = cyl1 + cub1 + tet1;

        Console.ForegroundColor = ConsoleColor.DarkBlue;
        Console.WriteLine("===== Combined Shapes =====");
        Console.ResetColor();

        Console.WriteLine("Composite Volume:   " + comp.Volume());
        Console.WriteLine("Composite Surface:  " + comp.SurfaceArea());
        Console.WriteLine("Shape count:        " + comp.GetShapes().Count);

        Console.WriteLine(" ");

        // Sort
        comp.SortShapes();

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("===== Sorted Shapes by Volume (ascending) =====");
        Console.ResetColor();

        var sorted = comp.GetShapes();
        for (int i = 0; i < sorted.Count; i++)
        {
            Shape s = sorted[i];
            Console.WriteLine($"  [{i}] Volume: {s.Volume():F2} | Type: {s.GetType().Name}");
        }

        Console.WriteLine(" ");

        // Check IsIn -> access with [] -> copy constructor
        int index = comp.IsIn(cub1);

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("===== Copy & Equality Check =====");
        Console.ResetColor();

        Console.WriteLine("Cuboid 1 index after sort: " + index);
        Console.WriteLine(" ");

        // Access using []
        Shape selected = comp[index];

        // Copy constructor
        Shape copy = selected switch
        {
            Cylinder    c => new Cylinder(c),
            Cuboid      c => new Cuboid(c),
            Tetrahedron t => new Tetrahedron(t),
            _             => throw new Exception("Unknown shape type")
        };

        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine("===== Copied Shape =====");
        Console.ResetColor();

        Console.WriteLine("Copied shape volume: " + copy.Volume());

        // == equality check
        bool equal = (selected, copy) switch
        {
            (Cuboid      a, Cuboid      b) => a == b,
            (Cylinder    a, Cylinder    b) => a == b,
            (Tetrahedron a, Tetrahedron b) => a == b,
            _                              => false
        };

        Console.WriteLine("Original == Copy: " + equal);

        Console.WriteLine(" ");
    }
}