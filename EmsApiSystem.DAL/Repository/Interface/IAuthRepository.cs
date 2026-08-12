using EMSDAL.Entities;

namespace EMSDAL.Interfaces
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmailAsync(string email);

        Task AddUserAsync(User user);

        Task<User?> GetUserByRefreshTokenAsync(string refreshToken);

        Task UpdateUserAsync(User user);

        Task<User?> GetUserByIdAsync(int id);

        Task SaveChangesAsync();

        Task<User?> GetUserByVerificationTokenAsync(string token);

        

    }
}