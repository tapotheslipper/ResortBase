using ResortBase.Models.Entities;

namespace ResortBase.Queries
{
    public interface IBookingQueries
    {
        Task<List<Booking>> GetActiveByAccomodationAsync(int accomodationId, DateOnly form);
        Task<bool> HasOverlapAsync(int accomodationId, DateOnly checkIn, DateOnly checkOut);
        Task<List<Booking>> GetByUserAsync(int userId);
        Task AddAsync(Booking booking);
    }
}