using ResortBase.Queries;
using ResortBase.Models.View;

namespace ResortBase.Services
{
    public class ProfileService : IProfileService
    {
        private readonly IUserQueries _users;
        private readonly IBookingQueries _bookings;

        public ProfileService(IUserQueries users, IBookingQueries bookings)
        {
            _users = users;
            _bookings = bookings;
        }

        public async Task<ProfileDataViewModel?> GetDataAsync(int userId)
        {
            var user = await _users.GetByIdAsync(userId);
            return user == null ? null : new ProfileDataViewModel { FullName = user.FullName, Phone = user.Phone };
        }

        public async Task UpdateDataAsync(int userId, ProfileDataViewModel form)
        {
            var user = await _users.GetByIdAsync(userId);
            if (user == null) return;

            user.FullName = form.FullName.Trim();
            user.Phone = form.Phone?.Trim();
            await _users.UpdateAsync(user);
        }

        public async Task<ProfileBankViewModel?> GetBankAsync(int userId)
        {
            var user = await _users.GetByIdAsync(userId);
            return user == null ? null : new ProfileBankViewModel { BankName = user.BankName, BankAccount = user.BankAccount };
        }

        public async Task UpdateBankAsync(int userId, ProfileBankViewModel form)
        {
            var user = await _users.GetByIdAsync(userId);
            if (user == null) return;

            user.BankName = form.BankName?.Trim();
            user.BankAccount = form.BankAccount?.Trim();
            await _users.UpdateAsync(user);
        }

        public async Task<List<BookingHistoryItemViewModel>> GetHistoryAsync(int userId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var items = await _bookings.GetByUserAsync(userId);
            return items.Select(b => new BookingHistoryItemViewModel
            {
                AccomodationName = b.Accomodation?.Name ?? "",
                CheckIn = b.CheckIn,
                CheckOut = b.CheckOut,
                Guests = b.Guests,
                TotalPrice = b.TotalPrice,
                IsUpcoming = b.CheckOut >= today
            }).ToList();
        }
    }
}