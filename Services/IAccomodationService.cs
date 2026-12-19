using ResortBase.Models.View;

namespace ResortBase.Services
{
    public interface IAccomodationService
    {
        Task<List<AccomodationCardViewModel>> GetCardsAsync();
        Task<AccomodationDetailsViewModel?> GetDetailsAsync(int id);
    }
}