using System;

class ProductSign
{
    static void Main()
    {
        double a;
        double b;
        double c;
        int negativeCount = 0;

        a = double.Parse(Console.ReadLine());
        b = double.Parse(Console.ReadLine());
        c = double.Parse(Console.ReadLine());

        if (a == 0 || b == 0 || c == 0)
        {
            Console.WriteLine("Нуль");
            return;
        }

        if (a < 0)
        {
            negativeCount++;
        }
        if (b < 0)
        {
            negativeCount++;
        }
        if (c < 0)
        {
            negativeCount++;
        }

        if (negativeCount % 2 != 0)
        {
            Console.WriteLine("Негативний");
        }
        else
        {
            Console.WriteLine("Позитивний");
        }
    }
}