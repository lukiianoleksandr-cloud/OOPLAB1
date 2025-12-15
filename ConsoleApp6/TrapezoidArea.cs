using System;

class TrapezoidArea
{
    static void Main()
    {
        double a;
        double b;
        double h;
        double area;

        a = double.Parse(Console.ReadLine());
        b = double.Parse(Console.ReadLine());
        h = double.Parse(Console.ReadLine());

        area = (a + b) / 2 * h; 

        Console.WriteLine(area);
    }
}