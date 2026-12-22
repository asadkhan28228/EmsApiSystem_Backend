using EmsApiSystem.DAL.Entities;

namespace EMSDAL.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // Role Foreign Key
        public int RoleId { get; set; } = 3;

        // Role Navigation Property
        public Role? UserRole { get; set; }

        // Refresh Tokens Relationship
        public ICollection<RefreshToken> RefreshTokens { get; set; }
            = new List<RefreshToken>();

        public Employee? Employee { get; set; }

        public string? PasswordResetTokenHash { get; set; }

        public DateTime? PasswordResetTokenExpiry { get; set; }

        public bool IsEmailVerified { get; set; } = false;

        public string? EmailVerificationToken { get; set; }

        public DateTime? EmailVerificationTokenExpiry { get; set; }
    }
}