using Microsoft.EntityFrameworkCore;
using ResortBase.Data;
using ResortBase.Models.Entities;

namespace ResortBase.Queries
{
    public class PromotionQueries : IPromotionQueries
    {
        private readonly AppDbContext _db;

        public PromotionQueries(AppDbContext db) => _db = db;

        public Task<List<Promotion>> GetAllAsync() => _db.Promotions.AsNoTracking().OrderBy(p => p.Id).ToListAsync();
    }
}