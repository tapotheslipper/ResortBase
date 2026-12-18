using Microsoft.EntityFrameworkCore;
using ResortBase.Data;
using ResortBase.Models.Entities;

namespace ResortBase.Queries
{
    public class AccomodationQueries : IAccomodationQueries
    {
        private readonly AppDbContext _db;

        public AccomodationQueries(AppDbContext db) => _db = db;

        public Task<List<Accomodation>> GetAllAsync() => _db.Accomodations.AsNoTracking().OrderBy(a => a.Id).ToListAsync();

        public Task<Accomodation?> GetByIdAsync(int id) => _db.Accomodations.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
    }
}