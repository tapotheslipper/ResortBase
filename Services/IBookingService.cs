using ResortBase.Models.View;

namespace ResortBase.Services
{
    public interface IBookingService
    {
        Task<BookingFormViewModel> GetFormAsync(int? accomodationId);
        Task FillOptionsAsync(BookingFormViewModel form);
        Task<List<string>> GetBusyDatesAsync(int accomodationId);
        Task<string?> CreateAsync(int userId, BookingFormViewModel form);
    }
}