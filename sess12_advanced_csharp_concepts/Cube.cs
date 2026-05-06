using System;

namespace sess12_advanced_csharp_concepts
{
    public class Cube : Geometry
    {
        public override float CalcArea(float side)
        {
            return (side * side) * 6;
        }

        public override double CalcVolume(float side) => Math.Pow(side, 3);

        static void Main(string[] args)
        {
            // Prompt the user for the dimensions of the cube
            Console.WriteLine("Please enter the dimension/side of the cube.");
            float side = float.Parse(Console.ReadLine()!);

            // Declare and instantiate a new Cube
            Cube cube = new Cube();

            // Display the cube's dimensions
            Console.WriteLine($"Cube's Details" +
                              $"\n" + new string('-', 20) +
                              $"\nSide Length: {side}" +
                              $"\nSurface Area: {cube.CalcArea(side)}" +
                              $"\nVolume: {cube.CalcVolume(side)}" +
                              $"\n" + new string('-', 20));
        }
    }
}