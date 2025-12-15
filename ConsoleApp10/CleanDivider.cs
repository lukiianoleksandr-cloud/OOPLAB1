using System;

class CleanDivider
{
    static void Main()
    {
        int n;
        bool result;

        n = int.Parse(Console.ReadLine());

        // Перевірка, чи ділиться n на 9 АБО на 11 АБО на 13
        result = (n % 9 == 0) || (n % 11 == 0) || (n % 13 == 0);

        Console.WriteLine(result);
    }
}