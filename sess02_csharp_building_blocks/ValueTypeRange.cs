using System;

namespace sess02_csharp_building_blocks
{
    public class ValueTypeRange
    {
        static void Main(string[] args)
        {
            Console.WriteLine("C# numeric types, their size in byte(s), min. and max. values");
            Console.WriteLine(new string('-', 89));
            Console.WriteLine("Value type \t{0,-12} {1,25} {2,29}", "Size in Byte(s)", "Min. Value", "Max. Value");
            Console.WriteLine(new string('-', 89));

            Console.WriteLine(
                "sbyte:   {0,9} {1,38} {2,29}" +
                "\nbyte:    {3,9} {4,38} {5,29}" +
                "\nshort:   {6,9} {7,38} {8,29}" +
                "\nushort:  {9,9} {10,38} {11,29}" +
                "\nint:     {12,9} {13,38} {14,29}" +
                "\nuint:    {15,9} {16,38} {17,29}" +
                "\nlong:    {18,9} {19,38} {20,29}" +
                "\nulong:   {21,9} {22,38} {23,29}" +
                "\nfloat:   {24,9} {25,38} {26,29}" +
                "\ndouble:  {27,9} {28,38} {29,29}" +
                "\ndecimal: {30,9} {31,38} {32,29}",

                sizeof(sbyte), sbyte.MinValue, sbyte.MaxValue,      // 0, 1, 2
                sizeof(byte), byte.MinValue, byte.MaxValue,         // 3, 4, 5
                sizeof(short), short.MinValue, short.MaxValue,      // 6, 7, 8
                sizeof(ushort), ushort.MinValue, ushort.MaxValue,   // 9, 10, 11
                sizeof(int), int.MinValue, int.MaxValue,            // 12, 13, 14
                sizeof(uint), uint.MinValue, uint.MaxValue,         // 15, 16, 17
                sizeof(long), long.MinValue, long.MaxValue,         // 18, 19, 20
                sizeof(ulong), ulong.MinValue, ulong.MaxValue,      // 21, 22, 23
                sizeof(float), float.MinValue, float.MaxValue,      // 24, 25, 26
                sizeof(double), double.MinValue, double.MaxValue,   // 27, 28, 29
                sizeof(decimal), decimal.MinValue, decimal.MaxValue // 30, 31, 32
            );

            Console.WriteLine(new string('-', 89));
        }
    }
}