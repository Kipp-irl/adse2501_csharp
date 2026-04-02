namespace sess07_properties_records_indexers
{
    /// <summary>
    /// Represents a book with details such as its ID, title, author, and price.
    /// </summary>
    public class Book
    {
        /// <summary>
        /// Gets or sets the unique identifier for the book.
        /// </summary>
        public uint BookID { get; set; }

        /// <summary>
        /// Gets or sets the title of the book.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the book's author.
        /// </summary>
        public string Author { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the book's price.
        /// </summary>
        public float Price { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Book"/> class with default values.
        /// </summary>
        public Book()
        {
            this.BookID = 0;
            this.Title = string.Empty;
            this.Author = string.Empty;
            this.Price = 0.0f;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Book"/> class with the specified details.
        /// </summary>
        /// <param name="bookID">The unique identifier for the book.</param>
        /// <param name="title">The title of the book.</param>
        /// <param name="author">The author of the book.</param>
        /// <param name="price">The price of the book.</param>
        public Book(uint bookID, string title, string author, float price)
        {
            this.BookID = bookID;
            this.Title = title;
            this.Author = author;
            this.Price = price;
        }

        /// <summary>
        /// Returns a formatted string representing the book's details.
        /// </summary>
        /// <returns>A string containing the formatted book details.</returns>
        public override string ToString()
        {
            return $"Book Details" +
                   $"\n" + new string('-', 55) +
                   $"\nBook ID: {this.BookID}" +
                   $"\nBook Title: {this.Title}" +
                   $"\nBook Author: {this.Author}" +
                   $"\nBook Price: {this.Price}" +
                   $"\n" + new string('-', 55);
        }
    }
}