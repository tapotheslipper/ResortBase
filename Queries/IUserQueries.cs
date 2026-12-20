using ResortBase.Models.Entities;

namespace ResortBase.Queries
{
    public interface IUserQueries
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
    }
}