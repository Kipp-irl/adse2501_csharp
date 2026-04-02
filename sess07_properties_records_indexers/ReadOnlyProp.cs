namespace sess07_properties_records_indexers
{
    /// <summary>
    /// Program to demonstrate a read-only property to display the current time.
    /// </summary>
    public class ReadOnlyProp
    {
        private DateTime currentTime = DateTime.Now;

        /// <summary>
        /// Gets the current time. This property is read-only.
        /// </summary>
        public DateTime CurrentTime { get { return currentTime; } }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// <param name="args">Command-line arguments.</param>
        static void Main(string[] args)
        {
            Console.WriteLine($"The current time is {new ReadOnlyProp().CurrentTime:T}");
        }
    }
}