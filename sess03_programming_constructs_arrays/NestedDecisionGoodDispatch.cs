namespace sess03_programming_constructs_arrays
{
    /// <summary>
    /// Program that uses nested selection/decision contruct to determin whether or not
    /// to accept goods delivered to a company and the department they are to be dispatched to.
    /// </summary>
    public class NestedDecisionGoodDispatch
    {
        static void Main(string[] args)
        {
            //Variables to be used in the program
            bool goodsOk = false;
            string? department = "Marketing";

            //prompt the user for the condition of the delivered goods
            Console.WriteLine("Are the goods damaged?\n 'Y' or 'y' for 'yes' or");
            char goodsStatus = Console.ReadKey().KeyChar;

            if(goodsStatus == 'N' || goodsStatus == 'n')
                    goodsOk = true;

            if (!goodsOk)
            {
                Console.WriteLine($"\nGoods are damaged and should be returned to the manufacture");

            }
            else
            {
                //Prompt the user for the departments the goods that are to be sent/dispatched
                Console.WriteLine("\nWhich department should the good be dispatched to?");
                department = Console.ReadLine().ToLower();

                switch(department)
                {
                    case "sales":
                        Console.WriteLine("Goods are being displatched to the sales department");
                        break;
                    case "marketing":
                        Console.WriteLine("Goods are being displatched to the Marketing department");
                        break;
                    case "IT":
                        Console.WriteLine("Goods are being displatched to the IT department");
                        break;
                    case "accounts":
                        Console.WriteLine("Goods are being displatched to the Accounts department");
                        break;
                    default:
                        Console.WriteLine("Goods are OK. Kindly confirm the department they should be dispatched to!");
                        break;
                }
            }
        }
    }
}
