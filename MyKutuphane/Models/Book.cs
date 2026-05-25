namespace MyKutuphane.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string BookName { get; set; }
        public string AuthorName { get; set; }
        public string Category { get; set; }
        public int PublishYear { get; set; }
        public bool IsAvailable { get; set; }
    }
}
