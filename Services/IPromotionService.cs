using ResortBase.Models.View;

namespace ResortBase.Services
{
    public interface IPromotionService
    {
        Task<List<PromotionViewModel>> GetAllAsync();
    }
}