using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter dividend");
        double dividend = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Enter divisor");
        double divisor = Convert.ToDouble(Console.ReadLine());

        double result = dividend % divisor;

        if (Math.Abs(result) < 0.000001) 
        {
            Console.WriteLine("Multiples");
        }
        else
        {
            Console.WriteLine("Not multiples");
        }
    }
}