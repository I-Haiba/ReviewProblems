using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter first integer: ");
        int numberA = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter second integer: ");
        int numberB = Convert.ToInt32(Console.ReadLine());

        int total = numberA + numberB;
        int times = numberA * numberB;
        int minus = numberA - numberB;
        int division = numberA / numberB;
        int mod = numberA % numberB;

        Console.WriteLine("\nCalculated values:");
        Console.WriteLine($"Sum: {total}");
        Console.WriteLine($"Product: {times}");
        Console.WriteLine($"Difference: {minus}");
        Console.WriteLine($"Quotient: {division}");
        Console.WriteLine($"Remainder: {mod}");
    }
}