using ResortBase.Models.View;

namespace ResortBase.Services
{
    public interface IProfileService
    {
        Task<ProfileDataViewModel?> GetDataAsync(int userId);
        Task UpdateDataAsync(int userId, ProfileDataViewModel form);
        Task<ProfileBankViewModel?> GetBankAsync(int userId);
        Task UpdateBankAsync(int userId, ProfileBankViewModel form);
        Task<List<BookingHistoryItemViewModel>> GetHistoryAsync(int userId);
    }
}