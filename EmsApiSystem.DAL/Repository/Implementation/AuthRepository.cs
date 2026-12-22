using EMSDAL.Context;
using EMSDAL.Entities;
using EMSDAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EMSDAL.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get User By Email
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .Include(x => x.UserRole)
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        // Get User By Id
        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users
                .Include(x => x.UserRole)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // Get User By Verification Token
        public async Task<User?> GetUserByVerificationTokenAsync(
            string token)
        {
            return await _context.Users
                .Include(x => x.UserRole)
                .FirstOrDefaultAsync(x =>
                    x.EmailVerificationToken == token);
        }

        // Get Role By Name
        public async Task<Role?> GetRoleByNameAsync(
            string roleName)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(x =>
                    x.Name == roleName);
        }

        // Get Refresh Token With Tracking
        public async Task<RefreshToken?> GetRefreshTokenAsync(
            string tokenHash)
        {
            return await _context.RefreshTokens
                .AsTracking()
                .Include(x => x.User)
                .ThenInclude(x => x.UserRole)
                .FirstOrDefaultAsync(x =>
                    x.Token == tokenHash);
        }

        // Add Refresh Token
        public async Task AddRefreshTokenAsync(
            RefreshToken refreshToken)
        {
            await _context.RefreshTokens
                .AddAsync(refreshToken);
        }

        // Revoke All User Refresh Tokens
        public async Task RevokeUserRefreshTokensAsync(
            int userId)
        {
            var tokens = await _context.RefreshTokens
                .AsTracking()
                .Where(x =>
                    x.UserId == userId &&
                    !x.IsRevoked)
                .ToListAsync();

            foreach (var token in tokens)
            {
                token.IsRevoked = true;
            }
        }

        // Add User
        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        // Update User
        public Task UpdateUserAsync(User user)
        {
            _context.Entry(user).State =
                EntityState.Modified;

            return Task.CompletedTask;
        }

        // Save Changes
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}