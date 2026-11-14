using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Exercise3 Project.");

        string playAgain = "yes";

        while (playAgain.ToLower() == "yes")
        {
            Random randomGenerator = new Random();
            int magicNumber = randomGenerator.Next(1, 101);

            int guess = -1;
            int guessCount = 0;

            Console.WriteLine("\nWelcome to Guess My Number!");
            Console.WriteLine("I have picked a number between 1 and 100.");

            while (guess != magicNumber)
            {
                Console.Write("What is your guess? ");
                string userInput = Console.ReadLine();

                if (!int.TryParse(userInput, out guess))
                {
                    Console.WriteLine("Please enter a valid whole number.");
                    continue;
                }

                guessCount++;

                if (guess < magicNumber)
                {
                    Console.WriteLine("Higher");
                }
                else if (guess > magicNumber)
                {
                    Console.WriteLine("Lower");
                }
                else
                {
                    Console.WriteLine("You guessed it!");
                    Console.WriteLine($"You made {guessCount} guesses.");
                }
            }

            Console.Write("\nWould you like to play again? (yes/no): ");
            playAgain = Console.ReadLine() ?? "";
        }

        Console.WriteLine("Thank you for playing!");
    }
}
        
