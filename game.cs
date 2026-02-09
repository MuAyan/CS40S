using System;
using System.Collections.Generic;

class Prime
{
    static void Main()
    {
        Console.WriteLine("Choose a number: ");
        int numb;

        if (!int.TryParse(Console.ReadLine(), out numb) || numb <= 1)
        {
            Console.WriteLine("Invalid number");
            return;
        }

        List<int> factors = new List<int>();
        int divisor = 2;

        while (numb > 1)
        {
            if (numb % divisor == 0)
            {
                factors.Add(divisor);
                numb /= divisor;   // reduce the number
            }
            else
            {
                divisor++;        // try next possible factor
            }
        }

        Console.WriteLine("Prime factorization:");
        foreach (int f in factors)
        {
            Console.Write(f + " ");
        }
    }
}
