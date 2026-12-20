using ResortBase.Models.Entities;
using ResortBase.Models.View;

namespace ResortBase.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(RegisterViewModel form);
        Task<User?> LoginAsync(LoginViewModel form);
    }
}