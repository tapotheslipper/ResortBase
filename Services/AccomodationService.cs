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
                ImagePath = a.ImagePath
            }).ToList();
        }
    }
}