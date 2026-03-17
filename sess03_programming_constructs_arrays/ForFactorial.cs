using System;

namespace sess03_programming_constructs_arrays
{
    public class ForFactorial
    {
        static void Main(string[] args)
        {
            // Variables to be used in the program
            uint? userNum;
            ulong factorial = 1LU;

            // Prompt the user for a positive number whose factorial they'd like to know
            Console.WriteLine("Please enter a number and I'll tell you its factorial ->");
            userNum = uint.Parse(Console.ReadLine());

            for (uint n = 1; n <= userNum; factorial *= n++) ; // compute the factorial using a for loop without a b

            // Display the factorial
            Console.WriteLine($"\nThe factorial of {userNum} is {factorial}");
        }
    }
}