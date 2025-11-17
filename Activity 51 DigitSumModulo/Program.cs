using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter an integer");
        int number = Convert.ToInt32(Console.ReadLine());

        int sum = 0;

        while (number > 0)
        {
            int lastDigit = number % 10;   
            sum += lastDigit;              
            number = number / 10;          
        }

        Console.WriteLine("Sum: " + sum);
    }
}