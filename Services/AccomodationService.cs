using ResortBase.Queries;
using ResortBase.Models.View;

namespace ResortBase.Services
{
    public class AccomodationService : IAccomodationService
    {
        private readonly IAccomodationQueries _queries;

        public AccomodationService(IAccomodationQueries queries) => _queries = queries;

        public async Task<List<AccomodationCardViewModel>> GetCardsAsync()
        {
            var items = await _queries.GetAllAsync();
            return items.Select(a => new AccomodationCardViewModel
            {
                Id = a.Id,
                Name = a.Name,
                ShortDescription = a.ShortDescription,
                Capacity = a.Capacity,
                ImagePath = a.ImagePath
            }).ToList();
        }

        public async Task<AccomodationDetailsViewModel?> GetDetailsAsync(int id)
        {
            var a = await _queries.GetByIdAsync(id);
            if (a == null) return null;

            return new AccomodationDetailsViewModel
            {
                Id = a.Id,
                Name = a.Name,
                Description = a.Description,
                Capacity = a.Capacity,
                Price = a.Price,
                ImagePath = a.ImagePath
            };
        }
    }
}