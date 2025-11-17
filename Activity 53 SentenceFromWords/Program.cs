using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter words of a sentence one by one including punctuation:");

        string sentence = "";
        string word;

        while (true)
        {
            word = Console.ReadLine();

           
            sentence += word + " ";

          
            if (word.EndsWith(".") || word.EndsWith("!") || word.EndsWith("?"))
            {
                break;
            }
        }

        Console.WriteLine(sentence.Trim());
    }
}