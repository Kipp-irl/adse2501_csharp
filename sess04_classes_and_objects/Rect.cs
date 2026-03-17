namespace sess04_classes_and_methods
{
    /// <summary>
    /// The rect class will be used to create Rectangle objects.
    /// </summary>
    public class Rect
    {
        // Fields 
        private uint length;
        private uint width;

        // Default constructor
        public Rect()
        {
            this.length = 0;
            this.width = 0;
        }

        // Parameterized constructor
        public Rect(uint length, uint width)
        {
            this.length = length;
            this.width = width;
        }

        public uint GetLength() { return this.length; }

        public void SetLength(uint length) { this.length = length; }

        public uint GetWidth() { return this.width; }

        public void SetWidth(uint width) { this.width = width; }

        public ulong CalcArea() { return this.length * this.width; }

        // Fixed: Added 'u' to 2 to prevent int/uint mismatch
        public ulong CalcPerimeter() { return 2u * (this.length + this.width); }

        // Fixed: Removed the '?' from string for GDB compatibility
        public override string? ToString()
        {
            return $"Rectangle's Dimensions" +
                   $"\n---------------------------------------" +
                   $"\nLength: {this.GetLength()}" +
                   $"\nWidth: {this.GetWidth()}" +
                   $"\nArea: {this.CalcArea()}" +
                   $"\nPerimeter: {this.CalcPerimeter()}" +
                   $"\n---------------------------------------";
        }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            Rect r1 = new Rect(10, 6);
            Console.WriteLine(r1.ToString());
        }
    }
}