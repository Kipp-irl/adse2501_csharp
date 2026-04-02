using System.Security.Cryptography.X509Certificates;

namespace sess05_inheritance_and_polymorphism
{
    /// <summary>
    /// Program to demonstrate inheritance and object instantiation
    /// </summary>
    public class DemoBat : Bat
    {
        static void Main(string[] args)
        {
            DemoBat batman = new DemoBat();

            //Set the properties for the Bat from various base classes
            batman.food = "insects or fruits";
            batman.activity = "Bats are nocturnal";
            batman.habitat = "Batcave";

            //Display the details of the DemoBat object
            batman.DisplayBatDetails();
        }
        private void DisplayBatDetails()
        {
            Console.WriteLine($"Details of the bat" +
                              $"\n" + new string('-', 50));

            this.Eat(food);

            Console.WriteLine(
                $"Number of wings: {Wings}" +
                $"\nNumber of legs: {Legs}" +
                $"\nNumber of ears: {Ears}");

            Console.Write("Reproduction: ");
            MultiplyMammal("\nBat");

            Console.Write("Behaviour: ");
            DisplayBatBehaviour();

            Console.WriteLine($"\n" + new string('-', 50));
        }
    }
}
