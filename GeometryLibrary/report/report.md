# Report

Course: C# Development SS2026 (4 ECTS, 3 SWS)

Student ID: CC241062

BCC Group: B

Name: Antonia Hruschka

## Methodology: 
I approached this assignment similarly to the lesson we did on graphs. There is one generic shape class and four additional individual shapes (tetrahedron, cuboid, cylinder, compositeShape) that each inherit from the initial Shape class. Each of them has a SurfaceArea() and Volume() function, which is then used to compare the shapes. 

## Additional Features
I made the console output look a bit nicer than just having a list of labels and values. It makes it a lot more readable in my opinion. 

## Discussion/Conclusion
I had some trouble with the CompositeShape and its subsequent sorting. Whenever I added more than two shapes together, the index of the returned shape would be negative. I made a logical error here - instead of, for example, cyl1 + tet1 + cub1 = CompositeShape, the program would calculate it like this: (cyl1 + cyl2) + cub1, which made the list look like this: [(CompositeShape containing cyl1 + tet1), cub1]. So when I searched for the cylinder, it would return an error, since they were nested inside the CompositeShape and not directly in the list, thus returning an index of -1.

## Diagram: 
![Class Diagram](./ShapeDiagram.png)

## References: 
-------
