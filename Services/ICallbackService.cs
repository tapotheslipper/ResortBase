using ResortBase.Models.View;

namespace ResortBase.Services
{
    public interface ICallbackService
    {
        Task CreateAsync(CallbackFormViewModel form);
    }
}