using System;

class Program
{
    static void Main(string[] args)
    {
        // CREATIVITY FEATURES:
        // This program uses a library of scriptures and randomly selects
        // one for each session. It hides three previously visible words
        // at a time, displays memorization progress, and preserves
        // punctuation while hiding words.

        Scripture scripture = ScriptureLibrary.GetRandomScripture();

        while (true)
        {
            Console.Clear();

            Console.WriteLine("=================================");
            Console.WriteLine("       SCRIPTURE MEMORIZER");
            Console.WriteLine("=================================\n");

            Console.WriteLine(scripture.GetDisplayText());

            Console.WriteLine();

            int hiddenWords = scripture.GetHiddenWordCount();
            int totalWords = scripture.GetTotalWordCount();

            Console.WriteLine(
                $"Progress: {hiddenWords}/{totalWords} words hidden."
            );

            if (scripture.IsCompletelyHidden())
            {
                Console.WriteLine("\nCongratulations!");
                Console.WriteLine("You have hidden all the words.");
                break;
            }

            Console.WriteLine(
                "\nPress ENTER to hide three more words or type 'quit' to exit:"
            );

            string input = Console.ReadLine() ?? "";

            if (input.Trim().ToLower() == "quit")
            {
                break;
            }

            if (input.Length == 0)
            {
                scripture.HideRandomWords(3);
            }
            else
            {
                Console.WriteLine(
                    "Please press ENTER or type quit."
                );

                Console.WriteLine("Press ENTER to continue.");
                Console.ReadLine();
            }
        }

        Console.WriteLine("\nThank you for using Scripture Memorizer!");
    }
}