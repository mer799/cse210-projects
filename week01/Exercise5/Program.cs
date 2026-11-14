using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Exercise5 Project.");
        // Display the welcome message
        DisplayWelcome();

        // Get the user's name
        string name = PromptUserName();

        // Get the user's favorite number
        int number = PromptUserNumber();

        // Calculate the square of the number
        int squaredNumber = SquareNumber(number);

        // Display the final result
        DisplayResult(name, squaredNumber);
    }

    // Function 1: Display welcome message
    static void DisplayWelcome()
    {
        Console.WriteLine("Welcome to the Program!");
    }

    // Function 2: Ask for and return the user's name
    static string PromptUserName()
    {
        Console.Write("Please enter your name: ");
        string name = Console.ReadLine() ?? "";

        return name;
    }

    // Function 3: Ask for and return the user's favorite number
    static int PromptUserNumber()
    {
        while (true)
        {
            Console.Write("Please enter your favorite number: ");
            string userInput = Console.ReadLine() ?? "";

            if (int.TryParse(userInput, out int number))
            {
                return number;
            }

            Console.WriteLine("Please enter a valid whole number.");
        }
    }

    // Function 4: Calculate and return the square
    static int SquareNumber(int number)
    {
        int square = number * number;

        return square;
    }

    // Function 5: Display the result
    static void DisplayResult(string name, int squaredNumber)
    {
        Console.WriteLine($"{name}, the square of your number is {squaredNumber}");
    }
}