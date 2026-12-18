using ResortBase.Models.View;

namespace ResortBase.Services
{
    public interface IReviewService
    {
        Task<List<ReviewViewModel>> GetLatestAsync(int count);
    }
}