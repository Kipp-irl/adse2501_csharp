using System;
using System.Collections.Generic;
using System.Text;

namespace sess12_advanced_csharp_concepts
{
    /// <summary>
    /// Represents a car with details such as make, model, units sold and price.
    /// </summary>
    public class Car
    {
        public string Make { get; set; }
        public string Model { get; set; }

        // Updated to match the instructor's 'uint' and 'float' types
        public uint UnitsSold { get; set; }
        public float Price { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Car"/> class.
        /// </summary>
        /// <param name="make">The make of the car.</param>
        /// <param name="model">The model of the car.</param>
        /// <param name="unitsSold">The number of units sold.</param>
        /// <param name="price">The price of the car.</param>
        public Car(string make, string model, uint unitsSold, float price)
        {
            this.Make = make;
            this.Model = model;
            this.UnitsSold = unitsSold;
            this.Price = price;
        }

        public override string ToString()
        {
            return $"Car Details" +
                   $"\n" + new string('-', 60) +
                   $"\nMake: {this.Make}" +
                   $"\nModel: {this.Model}" +
                   $"\nUnits Sold: {this.UnitsSold}" +
                   $"\nPrice: {this.Price:C}" +
                   $"\n" + new string('-', 60);
        }
    }
}