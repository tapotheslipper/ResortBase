using Microsoft.AspNetCore.Identity;
using ResortBase.Models.Entities;
using ResortBase.Queries;
using ResortBase.Models.View;

namespace ResortBase.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserQueries _users;
        private readonly PasswordHasher<User> _hasher = new();

        public AuthService(IUserQueries users) => _users = users;

        public async Task<User?> RegisterAsync(RegisterViewModel form)
        {
            var email = form.Email.Trim().ToLowerInvariant();
            if (await _users.GetByEmailAsync(email) != null) return null;

            var user = new User
            {
                Email = email,
                FullName = form.FullName.Trim()
            };
            user.PasswordHash = _hasher.HashPassword(user, form.Password);
            await _users.AddAsync(user);
            return user;
        }

        public async Task<User?> LoginAsync(LoginViewModel form)
        {
            var user = await _users.GetByEmailAsync(form.Email.Trim().ToLowerInvariant());
            if (user == null) return null;

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, form.Password);
            return result == PasswordVerificationResult.Failed ? null : user;
        }
    }
}