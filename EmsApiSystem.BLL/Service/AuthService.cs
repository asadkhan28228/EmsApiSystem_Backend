using EmsApiSystem.BLL.Dto.Authentication;
using EmsApiSystem.BLL.Interfaces;
using EMSBLL.Helpers;
using EMSBLL.Interfaces;
using EMSDAL.Constants;
using EMSDAL.Entities;
using EMSDAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace EMSBLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repository;
        private readonly PasswordHasher _passwordHasher;
        private readonly IJwtService _jwtService;
        private readonly IEmailService _emailService;
        private readonly IAuditService _auditService;
        private readonly IConfiguration _configuration;

        public AuthService(
            IAuthRepository repository,
            PasswordHasher passwordHasher,
            IJwtService jwtService,
            IEmailService emailService,
            IAuditService auditService,
            IConfiguration configuration)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
            _emailService = emailService;
            _auditService = auditService;
            _configuration = configuration;
        }

        //=========================================
        // Register
        //=========================================
        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            var email = dto.Email.Trim();

            var existingUser =
                await _repository.GetUserByEmailAsync(email);

            if (existingUser != null)
                return "Email already exists";

            var employeeRole =
                await _repository.GetRoleByNameAsync(Roles.Employee)
                ?? throw new InvalidOperationException(
                    "Employee role is not configured.");

            User newUser = new User
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                PasswordHash = _passwordHasher.HashPassword(dto.Password),
                IsActive = true,
                IsEmailVerified = true,
                RoleId = employeeRole.Id,
                UserRole = employeeRole
            };

            await _repository.AddUserAsync(newUser);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Register",
                "Authentication",
                $"User '{newUser.Email}' registered.");

            return "User Registered Successfully";
        }

        //=========================================
        // Assign Role
        //=========================================
        public async Task<string> AssignRoleAsync(AssignRoleDto dto)
        {
            var allowedRoles = new[]
            {
                Roles.Admin,
                Roles.HR,
                Roles.Employee
            };

            var role = allowedRoles.FirstOrDefault(r =>
                string.Equals(
                    r,
                    dto.Role?.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (role == null)
                return "Invalid Role";

            var user = await _repository.GetUserByIdAsync(dto.UserId);

            if (user == null)
                return "User Not Found";

            if (!user.IsActive)
                return "User Account Is Inactive";

            if (user.UserRole?.Name == Roles.Admin)
                return "Existing Admin Role Cannot Be Changed";

            var selectedRole =
                await _repository.GetRoleByNameAsync(role)
                ?? throw new InvalidOperationException(
                    "Selected role is not configured.");

            user.RoleId = selectedRole.Id;
            user.UserRole = selectedRole;

            await _repository.RevokeUserRefreshTokensAsync(user.Id);

            await _repository.UpdateUserAsync(user);
            await _repository.SaveChangesAsync();

            return "Role Assigned Successfully";
        }

        //=========================================
        // Login
        //=========================================
        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var user =
                await _repository.GetUserByEmailAsync(dto.Email.Trim());

            if (user == null || !user.IsActive)
                return null;

            bool isPasswordValid =
                _passwordHasher.VerifyPassword(
                    user.PasswordHash,
                    dto.Password);

            if (!isPasswordValid)
                return null;

            string accessToken =
                _jwtService.GenerateToken(user);

            await _repository.RevokeUserRefreshTokensAsync(user.Id);

            string refreshToken = GenerateRefreshToken();

            var expiry = DateTime.UtcNow.AddDays(7);

            await _repository.AddRefreshTokenAsync(
                new RefreshToken
                {
                    Token = HashResetToken(refreshToken),
                    UserId = user.Id,
                    ExpiryDate = expiry
                });

            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Login",
                "Authentication",
                $"User '{user.Email}' logged in.");

            return new AuthResponseDto
            {
                Token = accessToken,
                RefreshToken = refreshToken,
                ExpiryDate = expiry,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.UserRole?.Name
                    ?? throw new InvalidOperationException(
                        "User role was not found.")
            };
        }

        //=========================================
        // Hash Reset Token
        //=========================================
        private static string HashResetToken(string token)
        {
            return Convert.ToHexString(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(token)));
        }

        //=========================================
        // Forgot Password - Send Email Link
        //=========================================
        //=========================================
        // Forgot Password - Send 5 Digit OTP
        //=========================================
        public async Task<string> ForgotPasswordAsync(
            ForgotPasswordDto dto)
        {
            const string message =
                "If the account exists, a password reset code will be sent.";

            if (dto == null || string.IsNullOrWhiteSpace(dto.Email))
                return message;

            var user = await _repository.GetUserByEmailAsync(
                dto.Email.Trim());

            if (user == null || !user.IsActive)
                return message;

            // Generate a secure 5-digit OTP.
            string otp = RandomNumberGenerator
                .GetInt32(10000, 100000)
                .ToString();

            // Store only the OTP hash.
            user.PasswordResetTokenHash = HashResetToken(otp);

            // OTP expires after 15 minutes.
            user.PasswordResetTokenExpiry =
                DateTime.UtcNow.AddMinutes(15);

            await _repository.UpdateUserAsync(user);
            await _repository.SaveChangesAsync();

            var safeName =
                System.Net.WebUtility.HtmlEncode(user.FullName);

            var emailBody = $@"
        <div style='font-family:Arial,sans-serif;
                    max-width:600px;
                    margin:auto;
                    padding:25px;
                    background:#f8f9fa;
                    border-radius:10px;'>

            <h2 style='color:#dc3545;'>
                Employee Management System
            </h2>

            <p>Hello {safeName},</p>

            <p>Your password reset verification code is:</p>

            <div style='font-size:32px;
                        font-weight:bold;
                        letter-spacing:10px;
                        color:#dc3545;
                        background:white;
                        padding:20px;
                        text-align:center;
                        border-radius:8px;'>
                {otp}
            </div>

            <p>This code will expire after 15 minutes.</p>

            <p>If you did not request a password reset,
               please ignore this email.</p>
        </div>";

            try
            {
                await _emailService.SendEmailAsync(
                    user.Email,
                    "Password Reset Verification Code",
                    emailBody);
            }
            catch
            {
                // Invalidate OTP if email delivery fails.
                user.PasswordResetTokenHash = null;
                user.PasswordResetTokenExpiry = null;

                await _repository.UpdateUserAsync(user);
                await _repository.SaveChangesAsync();
            }

            return message;
        }

        //=========================================
        // Verify Password Reset OTP
        //=========================================
        public async Task<string> VerifyPasswordResetOtpAsync(
            string email,
            string otp)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(otp) ||
                otp.Length != 5 ||
                !otp.All(char.IsDigit))
            {
                return "Invalid or expired verification code";
            }

            var user = await _repository.GetUserByEmailAsync(
                email.Trim());

            if (user == null || !user.IsActive)
                return "Invalid or expired verification code";

            if (string.IsNullOrWhiteSpace(user.PasswordResetTokenHash) ||
                !user.PasswordResetTokenExpiry.HasValue ||
                user.PasswordResetTokenExpiry.Value <= DateTime.UtcNow)
            {
                return "Invalid or expired verification code";
            }

            var storedHash =
                Convert.FromHexString(user.PasswordResetTokenHash);

            var enteredHash =
                Convert.FromHexString(HashResetToken(otp));

            if (!CryptographicOperations.FixedTimeEquals(
                storedHash,
                enteredHash))
            {
                return "Invalid or expired verification code";
            }

            // Keep OTP temporarily so ResetPasswordAsync can verify it again.
            return "OTP Verified Successfully";
        }

        //=========================================
        // Reset Password
        //=========================================
        public async Task<string> ResetPasswordAsync(
            ResetPasswordDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Token) ||
                string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                return "Invalid or expired reset token";
            }

            var user = await _repository.GetUserByEmailAsync(
                dto.Email.Trim());

            if (user == null || !user.IsActive)
                return "Invalid or expired reset token";

            if (string.IsNullOrWhiteSpace(
                    user.PasswordResetTokenHash)
                || !user.PasswordResetTokenExpiry.HasValue
                || user.PasswordResetTokenExpiry.Value <= DateTime.UtcNow)
            {
                return "Invalid or expired reset token";
            }

            var enteredTokenHash =
                HashResetToken(dto.Token);

            // Compare token hashes in constant time.
            var storedHashBytes =
                Convert.FromHexString(user.PasswordResetTokenHash);

            var enteredHashBytes =
                Convert.FromHexString(enteredTokenHash);

            if (!CryptographicOperations.FixedTimeEquals(
                    storedHashBytes,
                    enteredHashBytes))
            {
                return "Invalid or expired reset token";
            }

            // Hash and update the new password.
            user.PasswordHash =
                _passwordHasher.HashPassword(dto.NewPassword);

            // Token can only be used once.
            user.PasswordResetTokenHash = null;
            user.PasswordResetTokenExpiry = null;

            // Revoke all existing refresh tokens.
            await _repository.RevokeUserRefreshTokensAsync(user.Id);

            await _repository.UpdateUserAsync(user);
            await _repository.SaveChangesAsync();

            // Add audit record after successful password reset.
            await _auditService.AddAuditAsync(
                "Reset Password",
                "Authentication",
                $"User ID {user.Id} reset their password.");

            return "Password Reset Successfully";
        }

        //=========================================
        // Refresh Token
        //=========================================
        public async Task<AuthResponseDto?> RefreshTokenAsync(
            string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return null;

            var stored = await _repository.GetRefreshTokenAsync(
                HashResetToken(refreshToken));

            if (stored == null ||
                stored.IsRevoked ||
                !stored.User.IsActive ||
                stored.ExpiryDate <= DateTime.UtcNow)
            {
                return null;
            }

            var user = stored.User;

            var accessToken =
                _jwtService.GenerateToken(user);

            var newToken = GenerateRefreshToken();

            var expiry = DateTime.UtcNow.AddDays(7);

            stored.IsRevoked = true;

            await _repository.AddRefreshTokenAsync(
                new RefreshToken
                {
                    Token = HashResetToken(newToken),
                    UserId = user.Id,
                    ExpiryDate = expiry
                });

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }

            return new AuthResponseDto
            {
                Token = accessToken,
                RefreshToken = newToken,
                ExpiryDate = expiry,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.UserRole?.Name
                    ?? throw new InvalidOperationException(
                        "User role was not found.")
            };
        }

        //=========================================
        // Change Password
        //=========================================
        public async Task<string> ChangePasswordAsync(
            int userId,
            ChangePasswordDto dto)
        {
            var user = await _repository.GetUserByIdAsync(userId);

            if (user == null || !user.IsActive)
                return "User Not Found";

            if (string.IsNullOrWhiteSpace(dto.CurrentPassword) ||
                string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                return "Current and new passwords are required";
            }

            if (!_passwordHasher.VerifyPassword(
                user.PasswordHash,
                dto.CurrentPassword))
            {
                return "Current Password is Incorrect";
            }

            if (_passwordHasher.VerifyPassword(
                user.PasswordHash,
                dto.NewPassword))
            {
                return "New Password Must Be Different";
            }

            user.PasswordHash =
                _passwordHasher.HashPassword(dto.NewPassword);

            user.PasswordResetTokenHash = null;
            user.PasswordResetTokenExpiry = null;

            await _repository.RevokeUserRefreshTokensAsync(user.Id);

            await _repository.UpdateUserAsync(user);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Change Password",
                "Authentication",
                $"User ID {user.Id} changed password.");

            return "Password Changed Successfully";
        }

        //=========================================
        // Update Profile
        //=========================================
        public async Task<string> UpdateProfileAsync(
            UpdateProfileDto dto)
        {
            var user = await _repository.GetUserByIdAsync(dto.Id);

            if (user == null)
                return "User Not Found";

            var emailUser =
                await _repository.GetUserByEmailAsync(dto.Email);

            if (emailUser != null && emailUser.Id != user.Id)
                return "Email already exists";

            user.FullName = dto.FullName;
            user.Email = dto.Email;

            await _repository.UpdateUserAsync(user);
            await _repository.SaveChangesAsync();

            return "Profile Updated Successfully";
        }

        //=========================================
        // Logout
        //=========================================
        public async Task<string> LogoutAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return "Invalid Refresh Token";

            var stored = await _repository.GetRefreshTokenAsync(
                HashResetToken(refreshToken));

            if (stored == null || stored.IsRevoked)
                return "Invalid Refresh Token";

            stored.IsRevoked = true;

            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Logout",
                "Authentication",
                $"User ID {stored.UserId} logged out.");

            return "Logout Successfully";
        }

        //=========================================
        // Generate Refresh Token
        //=========================================
        private string GenerateRefreshToken()
        {
            return Convert.ToHexString(
                RandomNumberGenerator.GetBytes(32));
        }
    }
}