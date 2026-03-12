using System;
using System.Collections.Generic;
using System.Text;

namespace sess02_csharp_building_blocks
{
    /// <summary>
    /// Program to demonstrate how to read from the user and convert them to their respective values.
    /// </summary>
    public class ReadUserDetails : SystemException
    {
        static void Main(string[] args)
        {
            //Variable to be use in the program
            string username;
            int age = 0;
            double salary = 0;

            try
            {
                Console.WriteLine("Please enter your name: ");
                username = Console.ReadLine() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(username))
                {
                    throw new ArgumentException("Name cannot be empty.");
                }

                Console.WriteLine("Please enter your age: ");
                string ageInput = Console.ReadLine() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(ageInput))
                {
                    throw new ArgumentException("Age cannot be empty.");
                }

                age = Convert.ToInt32(ageInput);

                Console.WriteLine("Please enter your salary: ");
                string salaryInput = Console.ReadLine() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(salaryInput))
                {
                    throw new ArgumentException("Salary cannot be empty.");
                }

                salary = Convert.ToDouble(salaryInput);

                Console.WriteLine($"Name: {username}\nAge: {age}\nSalary: {salary}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error: Invalid input format. {ex.Message}");
                Console.WriteLine("Please ensure age is a valid integer and salary is a valid number.");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Error: Number is too large or too small. {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }
    }
}
