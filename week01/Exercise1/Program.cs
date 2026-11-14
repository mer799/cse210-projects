using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Exercise1 Project.");
        Console.WriteLine("Welcome to My C# Program!");
        Console.WriteLine();

        Console.Write("What is your name? ");
  
        string name = Console.ReadLine();

        Console.Write("What school do you attend? ");
        string school = Console.ReadLine();

        Console.Write("How old are you? ");
        string age = Console.ReadLine();

        Console.Write("What is your favourite programming language? ");
        string language = Console.ReadLine();

        Console.WriteLine();
        Console.WriteLine("----- STUDENT INFORMATION -----");

        Console.WriteLine($"My name is {name}.");
        Console.WriteLine($"I attend {school}.");
        Console.WriteLine($"I am {age} years old.");
        Console.WriteLine($"My favourite programming language is {language}.");

        Console.WriteLine();
        Console.WriteLine("Thank you for using my program!");
    }
}
