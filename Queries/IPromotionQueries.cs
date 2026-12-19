using ResortBase.Models.Entities;

namespace ResortBase.Queries
{
    public interface IPromotionQueries
    {
        Task<List<Promotion>> GetAllAsync();
    }
}