using System.Globalization;
using ResortBase.Queries;
using ResortBase.Models.View;

namespace ResortBase.Services
{
    public class ReviewService : IReviewService
    {
        private static readonly CultureInfo Ru = new("ru-RU");
        private readonly IReviewQueries _queries;

        public ReviewService(IReviewQueries queries) => _queries = queries;

        public async Task<List<ReviewViewModel>> GetLatestAsync(int count)
        {
            var items = await _queries.GetLatestAsync(count);
            return items.Select(r => new ReviewViewModel
            {
                Author = r.AuthorName,
                DateText = r.Date.ToString("MMMM yyyy", Ru),
                Text = r.Text
            }).ToList();
        }
    }
}