using ResortBase.Models.Entities;

namespace ResortBase.Queries
{
    public interface IReviewQueries
    {
        Task<List<Review>> GetLatestAsync(int count);
    }
}