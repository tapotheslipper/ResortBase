using ResortBase.Queries;
using ResortBase.Models.View;

namespace ResortBase.Services
{
    public class PromotionService : IPromotionService
    {
        private readonly IPromotionQueries _queries;

        public PromotionService(IPromotionQueries queries) => _queries = queries;

        public async Task<List<PromotionViewModel>> GetAllAsync()
        {
            var items = await _queries.GetAllAsync();
            return items.Select(p => new PromotionViewModel
            {
                Title = p.Title,
                Text = p.Text,
                Conditions = p.Conditions,
                ImagePath = p.ImagePath
            }).ToList();
        }
    }
}