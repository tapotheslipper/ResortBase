namespace ResortBase.Models.View
{
    public class AccomodationCardViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string ShortDescription { get; set; } = "";
        public int Capacity { get; set; }
        public string ImagePath { get; set; } = "";
    }
}