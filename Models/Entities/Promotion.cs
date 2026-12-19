namespace ResortBase.Models.Entities
{
    public class Promotion
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Text { get; set; } = "";
        public string Conditions { get; set; } = "";
        public string? ImagePath { get; set; }
    }
}