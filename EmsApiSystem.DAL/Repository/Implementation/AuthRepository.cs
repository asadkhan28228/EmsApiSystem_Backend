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

        // =========================================
        // Get User By Email
        // =========================================
        public async Task<User?> GetUserByEmailAsync(
            string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Email == email);
        }

        // =========================================
        // Get User By Id
        // =========================================
        public async Task<User?> GetUserByIdAsync(
            int id)
        {
            return await _context.Users
                .FindAsync(id);
        }

        // =========================================
        // Get User By Refresh Token
        // =========================================
        public async Task<User?>
            GetUserByRefreshTokenAsync(
                string refreshToken)
        {
            return await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.RefreshToken == refreshToken);
        }

        // =========================================
        // Get User By Email Verification Token
        // =========================================
        public async Task<User?>
            GetUserByVerificationTokenAsync(
                string token)
        {
            return await _context.Users
                .FirstOrDefaultAsync(x =>x.EmailVerificationToken == token);
        }

        // =========================================
        // Add User
        // =========================================
        public async Task AddUserAsync(
            User user)
        {
            await _context.Users.AddAsync(user);
        }

        // =========================================
        // Update User
        // =========================================
        public Task UpdateUserAsync(
            User user)
        {
            _context.Users.Update(user);

            return Task.CompletedTask;
        }

        // =========================================
        // Save Changes
        // =========================================
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}