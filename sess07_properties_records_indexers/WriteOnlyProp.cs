namespace sess07_properties_records_indexers
{
    /// <summary>
    /// Program to demonstrate a write-only property to retrieve/get a user's password.
    /// </summary>
    public class WriteOnlyProp
    {
        private string _password = string.Empty;

        /// <summary>
        /// Sets the user's password using a ternary operator for validation. This property is write-only.
        /// </summary>
        public string Password
        {
            set
            {
                _password = value == string.Empty ? "Sup3r$ecretPa55" : value;
            }
        }

        /// <summary>
        /// Gets or sets the user's username.
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// Returns a formatted string representing the user's account details.
        /// </summary>
        /// <returns>A formatted string with the username and password.</returns>
        public override string ToString()
        {
            return $"Account Details" +
                   $"\n" + new string('-', 55) +
                   $"\nUsername: {this.Username}" +
                   $"\nPassword: {this._password}" +
                   $"\n" + new string('-', 55);
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// <param name="args">Command-line arguments.</param>
        static void Main(string[] args)
        {
            WriteOnlyProp user1 = new WriteOnlyProp();

            Console.WriteLine("Please enter your username:");
            user1.Username = Console.ReadLine()!;

            Console.WriteLine("Please enter your password:");
            user1.Password = Console.ReadLine()!;

            Console.WriteLine(user1);
        }
    }
}