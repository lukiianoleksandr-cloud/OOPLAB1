using System;

class GreatAndOdd
{
    static void Main()
    {
        int n;
        bool result;

        
        n = int.Parse(Console.ReadLine());

        
        result = n > 20 && (n % 2 != 0);

        Console.WriteLine(result);
    }
}