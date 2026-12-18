using Microsoft.EntityFrameworkCore;
using ResortBase.Data;
using ResortBase.Models.Entities;

namespace ResortBase.Queries
{
    public class ReviewQueries : IReviewQueries
    {
        private readonly AppDbContext _db;

        public ReviewQueries(AppDbContext db) => _db = db;

        public Task<List<Review>> GetLatestAsync(int count) => _db.Reviews.AsNoTracking().OrderByDescending(r => r.Date).Take(count).ToListAsync();
    }
}