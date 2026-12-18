namespace ResortBase.Models.Entities
{
    public class Accomodation
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string ShortDescription { get; set; } = "";
        public string Description { get; set; } = "";
        public int Capacity { get; set; }
        public decimal Price { get; set; }
        public required string ImagePath { get; set; }

        public List<Booking> Bookings { get; set; } = new();
    }
}