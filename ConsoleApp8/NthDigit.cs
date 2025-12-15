using System;

class NthDigit
{
    static void Main()
    {
        int number;
        int n;

        number = int.Parse(Console.ReadLine());
        n = int.Parse(Console.ReadLine());

       
        int targetPower = 0;
        if (n >= 2) 
        {
            targetPower = n - 2;
        }

        int divisor = 1;

        for (int i = 0; i < targetPower; i++)
        {
            divisor *= 10;
        }

       
        if (n > 4 || (n >= 2 && number / divisor == 0))
        {
            Console.WriteLine("-");
        }
        else
        {
            int shiftedNumber = number / divisor;
            int nDigit = shiftedNumber % 10;
            Console.WriteLine(nDigit);
        }
    }
}