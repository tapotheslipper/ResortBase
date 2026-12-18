using ResortBase.Models.Entities;

namespace ResortBase.Queries
{
    public interface IAccomodationQueries
    {
        Task<List<Accomodation>> GetAllAsync();
        Task<Accomodation?> GetByIdAsync(int id);
    }
}