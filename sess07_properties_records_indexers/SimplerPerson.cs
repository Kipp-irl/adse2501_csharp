namespace sess07_properties_records_indexers
{
    /// <summary>
    /// Represents a basic person with demographic details.
    /// </summary>
    public class SimplerPerson
    {
        public string Names { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public char Gender { get; set; }
        public string Nationality { get; set; } = string.Empty;
    }
}