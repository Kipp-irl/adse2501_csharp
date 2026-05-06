using System;

namespace sess12_advanced_csharp_concepts;

/// <summary>
/// Program to demonstrate working with multiple anonymous methods using delegates
/// </summary>

// Delegate declared outside the class
delegate void Display();

public class MultipleAnonymous
{
    static void Main(string[] args)
    {
        // Instantiate the delegate with a first anonymous method
        Display disp = delegate
        {
            Console.WriteLine("Inside the first anonymous method.");
        };

        // Add the 2nd anonymous method to the delegate
        disp += delegate
        {
            Console.WriteLine("Inside the second anonymous method.");
        };

        // Prompt the user for their name
        Console.WriteLine("Please enter your ->");
        string? username = Console.ReadLine();

        // Add the 3rd anonymous method to the delegate
        disp += delegate
        {
            Console.WriteLine($"Hello {username}, from the 3rd anonymous method.!");
        };

        // Call/invoke the display delegate
        disp();
    }
}