using Microsoft.EntityFrameworkCore;
using ResortBase.Data;
using ResortBase.Models.Entities;

namespace ResortBase.Queries
{
    public class CallbackQueries : ICallbackQueries
    {
        private readonly AppDbContext _db;

        public CallbackQueries(AppDbContext db) => _db = db;

        public async Task AddAsync(Callback callbackRequest)
        {
            _db.Callbacks.Add(callbackRequest);
            await _db.SaveChangesAsync();
        }
    }
}