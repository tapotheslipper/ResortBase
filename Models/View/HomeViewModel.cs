namespace ResortBase.Models.View
{
    public class HomeViewModel
    {
        public List<AccomodationCardViewModel> Accomodations { get; set; } = new();
        public List<ReviewViewModel> Reviews { get; set; } = new();
    }
}