namespace ResortBase.Models.View
{
    public class AccomodationDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int Capacity { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; } = "";
    }
}