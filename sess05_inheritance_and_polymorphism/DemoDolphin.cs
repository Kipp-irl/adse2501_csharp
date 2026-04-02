namespace sess05_inheritance_and_polymorphism
{
    /// <summary>
    /// Program to demonstrate inheritance and object instantiation for the Dolphin class.
    /// </summary>
    public class DemoDolphin : Dolphin
    {
        static void Main(string[] args)
        {
            DemoDolphin flipper = new DemoDolphin();

            // Set the properties for the Dolphin from our Animal and Mammal base classes
            flipper.food = "fish and squid";               
            flipper.activity = "Dolphins swim in pods";   
            flipper.habitat = "Ocean";                     

            // Display the details of the DemoDolphin object
            flipper.DisplayDolphinDetails();
        }

        private void DisplayDolphinDetails()
        {
            Console.WriteLine($"Details of the dolphin" +
                              $"\n" + new string('-', 50));
            this.Eat(food);

            Console.WriteLine(
                $"Number of flippers: {Flippers}" +
                $"\nNumber of snouts: {Snout}" +
                $"\nNumber of blowholes: {Blowhole}" +
                $"\nNumber of fins: {Fins}");

            Console.Write("Reproduction: ");
            MultiplyMammal("\nDolphin");

            Console.Write("Behaviour: ");
            DisplayDolphinBehaviour();

            Console.WriteLine($"\n" + new string('-', 50));
        }
    }
}