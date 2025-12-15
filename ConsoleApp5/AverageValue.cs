using System;

class AverageValue
{
    static void Main()
    {
        int a;
        int b;
        int c;
        double average;

        a = int.Parse(Console.ReadLine());
        b = int.Parse(Console.ReadLine());
        c = int.Parse(Console.ReadLine());

        average = (double)(a + b + c) / 3; 

        Console.WriteLine(average);
    }
}