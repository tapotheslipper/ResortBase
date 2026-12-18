namespace ResortBase.Models.Entities
{
    public class Review
    {
        public int Id { get; set; }
        public string AuthorName { get; set; } = "";
        public string Text { get; set; } = "";
        public DateOnly Date { get; set; }
    }
}