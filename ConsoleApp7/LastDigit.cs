using System;

class LastDigit
{
    static void Main()
    {
        int n;
        int lastDigit;

        n = int.Parse(Console.ReadLine());

        lastDigit = n % 10; // Оператор залишку (%) для знаходження останньої цифри [cite: 211, 212]

        Console.WriteLine(lastDigit);
    }
}