using Microsoft.EntityFrameworkCore;
using ResortBase.Data;
using ResortBase.Models.Entities;

namespace ResortBase.Queries
{
    public class BookingQueries : IBookingQueries
    {
        private readonly AppDbContext _db;

        public BookingQueries(AppDbContext db) => _db = db;

        public Task<List<Booking>> GetActiveByAccomodationAsync(int accomodationId, DateOnly form) => _db.Bookings.AsNoTracking().Where(b => b.AccomodationId == accomodationId && b.CheckOut > form).ToListAsync();

        public Task<bool> HasOverlapAsync(int accomodationId, DateOnly checkIn, DateOnly checkOut) => _db.Bookings.AnyAsync(b => b.AccomodationId == accomodationId && b.CheckIn < checkOut && checkIn < b.CheckOut);

        public Task<List<Booking>> GetByUserAsync(int userId) => _db.Bookings.AsNoTracking().Include(b => b.Accomodation).Where(b => b.UserId == userId).OrderByDescending(b => b.CheckIn).ToListAsync();

        public async Task AddAsync(Booking booking)
        {
            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();
        }
    }
}