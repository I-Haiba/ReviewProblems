using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Is the lecture topic interesting? (y/n)");
        bool interesting = Console.ReadLine().ToLower() == "y";

        Console.WriteLine("Does one of your friends join? (y/n)");
        bool friendJoins = Console.ReadLine().ToLower() == "y";

        Console.WriteLine("Do you have problems with the assignment? (y/n)");
        bool assignmentProblem = Console.ReadLine().ToLower() == "y";

        bool goToLecture = interesting && (friendJoins || assignmentProblem);

        if (goToLecture)
        {
            Console.WriteLine("Go.");
        }
        else
        {
            Console.WriteLine("Stay.");
        }
    }
}