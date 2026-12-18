using Microsoft.EntityFrameworkCore;
using ResortBase.Data;
using ResortBase.Models.Entities;

namespace ResortBase.Queries
{
    public class SubscriberQueries : ISubscriberQueries
    {
        private readonly AppDbContext _db;

        public SubscriberQueries(AppDbContext db) => _db = db;

        public Task<bool> ExistsAsync(string email) => _db.Subscribers.AnyAsync(e => e.Email == email);

        public async Task AddAsync(Subscriber subscriber)
        {
            _db.Subscribers.Add(subscriber);
            await _db.SaveChangesAsync();
        }
    }
}