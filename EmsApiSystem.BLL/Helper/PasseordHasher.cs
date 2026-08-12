using Microsoft.AspNetCore.Identity;

namespace EMSBLL.Helpers
{
    public class PasswordHasher
    {
        private readonly PasswordHasher<object> _hasher = new();

        public string HashPassword(string password)
        {
            return _hasher.HashPassword(null!, password);
        }

        public bool VerifyPassword(string hash, string password)
        {
            var result = _hasher.VerifyHashedPassword(null!, hash, password);

            return result == PasswordVerificationResult.Success;
        }
    }
}