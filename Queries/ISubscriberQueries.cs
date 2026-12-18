using ResortBase.Models.Entities;

namespace ResortBase.Queries
{
    public interface ISubscriberQueries
    {
        Task<bool> ExistsAsync(string email);
        Task AddAsync(Subscriber subscriber);
    }
}