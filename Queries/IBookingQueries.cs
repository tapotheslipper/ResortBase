using ResortBase.Models.Entities;

namespace ResortBase.Queries
{
    public interface IBookingQueries
    {
        Task<List<Booking>> GetActiveByAccomodationAsync(int accomodationId, DateOnly form);
        Task<bool> HasOverlapAsync(int accomodationId, DateOnly checkIn, DateOnly checkOut);
        Task AddAsync(Booking booking);
    }
}