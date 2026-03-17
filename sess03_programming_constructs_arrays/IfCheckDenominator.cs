namespace sess03_programming_constructs_arrays
{
    /// <summary>
    /// Program to prevent divison by zero '0' using the if construct
    /// </summary>
    public class IfCheckDenominator
    {
        static void Main(string[] args)
        {
            //Variables to be used in the program
            uint numerator, denominator, quotient;

            //Prompe the user for a numerator
            Console.WriteLine("Please enter a numerator to be used in division: ");
            numerator = Convert.ToUInt32(Console.ReadLine());
        UserPrompt: // Label that will be used in a goto statement

            //Prompt the user for a denominator
            Console.WriteLine("Please enter a denominator to be used in division: ");
            denominator = Convert.ToUInt32(Console.ReadLine());

            //Check if the denominator is zero '0' and if so, prompt the user to enter a non-zero value
            if (denominator == 0) {
                Console.WriteLine("Please enter a non-zero '0' value as a division by zero " + "will cause errors!!");
                goto UserPrompt;
            }

            quotient = numerator / denominator;
            //Display the result of the division
            Console.WriteLine("{0} {1} {2} = {3}", numerator, '\u00f7', denominator, quotient);
        }
    }
}
