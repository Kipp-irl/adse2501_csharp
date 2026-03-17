using System;
using sess04_classes_and_methods;

namespace sess03_programming_constructs_arrays
{
    public class OneDimArrayRect
    {
        /// <summary>
        /// Program to demostrate the use of a one-dimensional array to store the reference/object type.
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            // Declare an array of Rectangles
            Rect[] rectangles;

            // Prompt the user for the number of rectangles they'd like to create
            Console.WriteLine("How many rectangles would you like to create?");
            uint numOfRects = uint.Parse(Console.ReadLine());

            // Initialise the rectangles array with the number of rectagles the user wishes to create
            rectangles = new Rect[numOfRects];

            uint len = 0, wid = 0;
            //
        }
    }
}