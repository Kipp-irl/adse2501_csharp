using System;

namespace sess10_generics_and_iterators;

/// <summary>
/// Program to demonstrate how to work with a user-defined/custom generic class.
/// </summary>
public class DemoGenericClass
{
    static void Main(string[] args)
    {
        int n; // looping variable

        // Declare value and reference types using the custom generic class.
        GenericClass<float> temps;
        GenericClass<string> computerGames;
        GenericClass<Person> people;

        int numOfItems;

        // --- TEMPERATURES (float) ---
        Console.WriteLine("How many temperatures do you wish to store?");
        numOfItems = int.Parse(Console.ReadLine()!);

        temps = new GenericClass<float>(numOfItems);

        for (n = 0; n < numOfItems; n++)
        {
            Console.WriteLine($"Please enter the value for temperature {n + 1}:");
            temps.AddItem(float.Parse(Console.ReadLine()!));
        }

        // --- COMPUTER GAMES (string) ---
        Console.WriteLine("\nHow many computer games do you wish to store?");
        numOfItems = int.Parse(Console.ReadLine()!);

        computerGames = new GenericClass<string>(numOfItems);

        for (n = 0; n < numOfItems; n++)
        {
            Console.WriteLine($"Please enter the title for game {n + 1}:");
            computerGames.AddItem(Console.ReadLine()!);
        }

        // --- PEOPLE (Custom Object) ---
        Console.WriteLine("\nHow many people would you like to store?");
        numOfItems = int.Parse(Console.ReadLine()!);

        people = new GenericClass<Person>(numOfItems);

        for (n = 0; n < numOfItems; n++)
        {
            Console.WriteLine($"Please enter the name of person {n + 1}:");
            string name = Console.ReadLine()!;

            Console.WriteLine($"Please enter {name}'s birth date:");
            DateTime dob = DateTime.Parse(Console.ReadLine()!);

            Console.WriteLine($"Please enter {name}'s gender (M/F):");
            char gender = char.Parse(Console.ReadLine()!);

            Console.WriteLine($"Please enter {name}'s email: ");
            string email = Console.ReadLine()!;

            Console.WriteLine($"Please enter {name}'s nationality: ");
            string nationality = Console.ReadLine()!;

            // Create/instantiate a new person and add them to the list of people
            people.AddItem(new Person(names: name, dob, gender, email, nationality));
        }

        // Display the details for each person (and the other collections!)
        Console.WriteLine("\n--- Temperatures ---");
        foreach (var temp in temps)
        {
            Console.WriteLine(temp);
        }

        Console.WriteLine("\n--- Computer Games ---");
        foreach (var game in computerGames)
        {
            Console.WriteLine(game);
        }

        Console.WriteLine("\n--- People ---");
        foreach (var person in people)
        {
            Console.WriteLine(person);
        }
    }
}