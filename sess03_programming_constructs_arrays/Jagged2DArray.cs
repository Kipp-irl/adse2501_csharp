using System;

namespace sess03_programming_constructs_arrays
{
    /// <summary>
    /// Program to demonstrate how to create a jagged 2-d array
    /// </summary>
    public class Jagged2DArray
    {
        static void Main(string[] args)
        {
            string[][] companies = new string[5][];

            companies[0] = new string[] { "Intel", "Oracle", "Google" }; //Tech
            companies[1] = new string[] { "Ford", "Mercedes", "Audi" }; //Car
            companies[2] = new string[] { "Samsung", "HelioTek", "Qualcom" }; //Phone
            companies[3] = new string[] { "AMD", "NVIDIA" }; //Graphics Cards 
            companies[4] = new string[] { "Edmund", "Lavender", "Theodora", "Shamim", "Dennis", "Victor" }; //Students


            // Display the contents of the jagged companies array
            for (int n = 0; n < companies.Length; n++)
            {
                int a = 0;
                Console.WriteLine($"List of companies in group {n + 1}: ");

                do
                {
                    Console.WriteLine($"{companies[n][a]} ");
                    a++;
                }
                while (a < companies[n].GetLength(0));

                Console.WriteLine();
            }
        }
    }
}