// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
Console.WriteLine("Welcome to My C# Program!");
Console.WriteLine();

string name = ReadRequiredInput("What is your name? ");
string school = ReadRequiredInput("What school do you attend? ");
int age = ReadValidAge();
string language = ReadRequiredInput("What is your favourite programming language? ");

Console.WriteLine();
Console.WriteLine("----- STUDENT INFORMATION -----");

Console.WriteLine($"My name is {name}.");
Console.WriteLine($"I attend {school}.");
Console.WriteLine($"I am {age} years old.");
Console.WriteLine($"My favourite programming language is {language}.");

Console.WriteLine();
Console.WriteLine("Thank you for using my program!");

static string ReadRequiredInput(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? value = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        Console.WriteLine("Please enter a valid value.");
    }
}

static int ReadValidAge()
{
    while (true)
    {
        Console.Write("How old are you? ");
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int age) && age >= 0)
        {
            return age;
        }

        Console.WriteLine("Please enter a valid age.");
    }
}
