using ResortBase.Models.Entities;
using ResortBase.Queries;
using ResortBase.Models.View;

namespace ResortBase.Services
{
    public class CallbackService : ICallbackService
    {
        private readonly ICallbackQueries _queries;

        public CallbackService(ICallbackQueries queries) => _queries = queries;

        public Task CreateAsync(CallbackFormViewModel form) => _queries.AddAsync(new Callback
        {
            Name = form.Name.Trim(),
            Phone = form.Phone.Trim(),
            Comment = form.Comment?.Trim()
        });
    }
}