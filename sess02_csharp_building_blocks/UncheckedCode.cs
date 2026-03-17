
namespace sess02_csharp_building_blocks
{
    /// <summary>
    /// This program demonstrates unchecked code to wrap overflows
    /// </summary>
    public class UncheckedCode
    {
        static void Main(string[] args)
        {
            int maxValue = int.MaxValue;

            unchecked //Unchecked code block: overflow will not throw an exception, it will wrap around
            {
                int result = maxValue + 1;
                Console.WriteLine($"Result of adding 1 to {maxValue} is {result}.");
            }
        }
    }
}
