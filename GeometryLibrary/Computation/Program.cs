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

        Console.ForegroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine("--- Volume ---");
        Console.ResetColor();

        //Volume
        Console.WriteLine("Cylinder Volume: " + cyl1.Volume());
        Console.WriteLine("Cuboid Volume: " + cub1.Volume());
        Console.WriteLine("Tetrahedron Volume: " + tet1.Volume());

        //Empty line for visual clarity
        Console.WriteLine(" ");

        Console.ForegroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine("--- Surface Area ---");
        Console.ResetColor();

        //Surface Area
        Console.WriteLine("Cylinder Surface Area: " + cyl1.SurfaceArea());
        Console.WriteLine("Cuboid Surface Area: " + cub1.SurfaceArea());
        Console.WriteLine("Tetrahedron Surface Area: " + tet1.SurfaceArea());

        Console.WriteLine(" "); 

        // Combine using +
        CompositeShape comp = cyl1 + cub1 + tet1;

        Console.ForegroundColor = ConsoleColor.DarkBlue;
        Console.WriteLine("===== Combined Shapes =====");
        Console.ResetColor();

        Console.WriteLine("Composite Volume: " + comp.Volume());
        Console.WriteLine("Composite Surface: " + comp.SurfaceArea());

        Console.WriteLine(" "); 

        // Sort
        comp.SortShapes();

        // Check IsIn
        int index = comp.IsIn(cub1);

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("===== Sorted Shape =====");
        Console.ResetColor();

        Console.WriteLine("Cuboid index after sort: " + index);
        
        Console.WriteLine(" "); 

        // Access using []
        Shape selected = comp[index];

        // Copy constructor
        Shape copy = selected switch
        {
            Cylinder c => new Cylinder(c),
            Cuboid c => new Cuboid(c),
            Tetrahedron t => new Tetrahedron(t),
            _ => throw new Exception("Unknown shape type")
        };

        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine("===== Copied Shape =====");
        Console.ResetColor();

        Console.WriteLine("Copied shape volume: " + copy.Volume());

        Console.WriteLine(" "); 
    }
}