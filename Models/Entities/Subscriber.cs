namespace ResortBase.Models.Entities
{
    public class Subscriber
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}