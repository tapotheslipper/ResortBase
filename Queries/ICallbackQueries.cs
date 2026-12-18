using ResortBase.Models.Entities;

namespace ResortBase.Queries
{
    public interface ICallbackQueries
    {
        Task AddAsync(Callback callbackRequest);
    }
}