using ResortBase.Models.Entities;
using ResortBase.Queries;

namespace ResortBase.Services
{
    public class SubscriberService : ISubscriberService
    {
        private readonly ISubscriberQueries _queries;

        public SubscriberService(ISubscriberQueries queries) => _queries = queries;

        public async Task<bool> SubscribeAsync(string email)
        {
            email = email.Trim().ToLowerInvariant();
            if (await _queries.ExistsAsync(email)) return false;
            await _queries.AddAsync(new Subscriber { Email = email });
            return true;
        }
    }
}