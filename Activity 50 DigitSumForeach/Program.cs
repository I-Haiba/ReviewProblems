using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter an integer");
        string input = Console.ReadLine();

        int total = 0;

        foreach (char digit in input)
        {
            if (char.IsDigit(digit))
            {
                int number = int.Parse(digit.ToString());
                total += number;
            }
        }

        Console.WriteLine("Sum: " + total);
    }
}