using System;
using System.Collections.Generic;
using System.Linq;

namespace sess12_advanced_csharp_concepts
{
    /// <summary>
    /// This program demonstates the use of Language Intergrated Query (LINQ) to query data from an in-memory list.
    /// </summary>
    public class DemoCarLINQ
    {
        public static void Main()
        {
            // Declare and Instantiate several car objects
            Car car1 = new Car("VW", "Golf", 270952, 25000f);
            Car car2 = new Car("Opel", "Astra", 56079, 22000f);
            Car car3 = new Car("Audi", "A4", 52493, 35000f);
            Car car4 = new Car("Ford", "Focus", 51667, 24000f);
            Car car5 = new Car("Nissan", "Fairlady", 95243, 40000f);
            Car car6 = new Car("Mazda", "RX-8", 42125, 30000f);
            Car car7 = new Car("VW", "Passat", 97586, 28000f);
            Car car8 = new Car("VW", "Polo", 67549, 20000f);
            Car car9 = new Car("Ford", "Shelby-500GT", 28000, 75000f);

            // Create a list of cars and add the above cars
            List<Car> cars = new List<Car>
            {
                car1, car2, car3, car4, car5, car6, car7, car8, car9
            };

            // List the Volkswagen ('VW') cars
            var vwCars = from car in cars
                         where car.Make.Contains("VW")
                         select car;

            Console.WriteLine("Volks Car Details");
            foreach (Car vwCar in vwCars)
            {
                Console.WriteLine(vwCar);
            }

            // List the cars with more than 50, 000 units sold
            var carWith50KSales = from car in cars
                                  where car.UnitsSold > 50000
                                  orderby car.UnitsSold descending
                                  select car;

            Console.WriteLine("\nCars wit over 50,000 units sold");
            foreach (Car carSold in carWith50KSales)
                Console.WriteLine(carSold);

            // TODO: use LINQ to get the total of all units sold
        }
    }
}