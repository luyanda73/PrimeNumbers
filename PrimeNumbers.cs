using System;

class PrimeNumbers
{
    static void Main()
    {
        Console.Write("Enter starting number: ");
        int start = int.Parse(Console.ReadLine());

        Console.Write("Enter ending number: ");
        int end = int.Parse(Console.ReadLine());

        Console.WriteLine("Prime numbers between {0} and {1} are:", start, end);

        for (int i = start; i <= end; i++)
        {
            if (IsPrime(i))
            {
                Console.Write(i + " ");
            }
        }
    }

    static bool IsPrime(int num)
    {
        if (num <= 1)
            return false;

        for (int i = 2; i <= Math.Sqrt(num); i++)
        {
            if (num % i == 0)
                return false;
        }
        return true;
    }
}
