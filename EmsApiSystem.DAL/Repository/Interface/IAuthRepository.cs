using EMSDAL.Entities;

namespace EMSDAL.Interfaces
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmailAsync(string email);

        Task AddUserAsync(User user);

        Task UpdateUserAsync(User user);

        Task<User?> GetUserByIdAsync(int id);

        Task SaveChangesAsync();

        Task<User?> GetUserByVerificationTokenAsync(string token);

        Task<Role?> GetRoleByNameAsync(string roleName);

        // Refresh Token Methods

        Task<RefreshToken?> GetRefreshTokenAsync(
            string tokenHash);

        Task AddRefreshTokenAsync(
            RefreshToken refreshToken);

        Task RevokeUserRefreshTokensAsync(
            int userId);
    }
}