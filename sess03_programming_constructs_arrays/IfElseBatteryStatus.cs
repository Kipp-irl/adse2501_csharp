namespace sess03_programming_constructs_arrays
{
    /// <summary>
    /// Program to demonstrate the if...else selection construct to demonstrate a message of the 
    /// phone's battery status
    /// </summary>
    public class IfElseBatteryStatus
    {
        static void Main(string[] args)
        {
            //Prompt the use for the percentage charge remaining in their battery
            Console.WriteLine("Please enter the percentage charge remaining in your battery: ");
            uint remainingCharge = Convert.ToUInt32(Console.ReadLine());

            if (remainingCharge > 20)
            {
                Console.WriteLine($"At {remainingCharge}%, your battery is OK");
            }
            else{
                Console.WriteLine($"{remainingCharge}%, please recharge your battery");
            }
        }
    }
}
