using EmsApiSystem.BLL.Dto.Authentication;
using EmsApiSystem.BLL.Interfaces;
using EMSBLL.Helpers;
using EMSBLL.Interfaces;
using EMSDAL.Entities;
using EMSDAL.Interfaces;
using EMSDAL.Repositories;

namespace EMSBLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repository;
        private readonly PasswordHasher _passwordHasher;
        private readonly IJwtService _jwtService;
        private readonly IEmailService _emailService;

        public AuthService(
            IAuthRepository repository,
            PasswordHasher passwordHasher,
            IJwtService jwtService,
            IEmailService emailService)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
            _emailService = emailService;
        }

        //=========================================
        // Register
        //=========================================
        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            var existingUser = await _repository.GetUserByEmailAsync(dto.Email);

            if (existingUser != null)
            {
                return "Email already exists";
            }
            var verificationToken = Guid.NewGuid().ToString("N");

            User newUser = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = _passwordHasher.HashPassword(dto.Password),
                IsActive = true,
                Role = string.IsNullOrWhiteSpace(dto.Role)
                    ? "Employee"
                    : dto.Role ,

                     EmailVerificationToken = verificationToken,

                EmailVerificationTokenExpiry = DateTime.UtcNow.AddHours(24)
            };

            await _repository.AddUserAsync(newUser);
            await _repository.SaveChangesAsync();

            var verificationLink = $"https://localhost:7001/api/Auth/verify-email?token={verificationToken}";

            // Email Body
            var emailBody = $@"
            <h2>Employee Management System</h2>

            <p>Hello {newUser.FullName},</p>

            <p>Please verify your email.</p>

            <a href='{verificationLink}'>Verify Email</a>";

            // Send Email
            await _emailService.SendEmailAsync(
                newUser.Email,
                "Verify Your Email",
                emailBody);
            return "User Registered Successfully";
        }

        //=========================================
        // Login
        //=========================================
        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _repository.GetUserByEmailAsync(dto.Email);

            if (user == null)
            {
                return null;
            }

            if (!user.IsActive)
            {
                return null;
            }

            bool isPasswordValid = _passwordHasher.VerifyPassword(user.PasswordHash,dto.Password);
            if (!isPasswordValid)
            {
                return null;
            }

            string accessToken = _jwtService.GenerateToken(user);

            string refreshToken = GenerateRefreshToken();

            user.RefreshToken = refreshToken;

            user.RefreshTokenExpiryDate =DateTime.UtcNow.AddDays(7);

            await _repository.SaveChangesAsync();

            return new AuthResponseDto
            {
                Token = accessToken,
                RefreshToken = refreshToken,
                ExpiryDate =user.RefreshTokenExpiryDate.Value,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            };
        }

        //=========================================
        // Refresh Token
        //=========================================
        public async Task<AuthResponseDto?> RefreshTokenAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return null;
            }

            var user =
                await _repository.GetUserByRefreshTokenAsync(
                    refreshToken);

            if (user == null)
            {
                return null;
            }

            if (user.RefreshTokenExpiryDate == null)
            {
                return null;
            }

            if (user.RefreshTokenExpiryDate <= DateTime.UtcNow)
            {
                user.RefreshToken = null;
                user.RefreshTokenExpiryDate = null;

                await _repository.SaveChangesAsync();

                return null;
            }

            string newAccessToken =
                _jwtService.GenerateToken(user);

            string newRefreshToken =
                GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;

            user.RefreshTokenExpiryDate =
                DateTime.UtcNow.AddDays(7);

            await _repository.SaveChangesAsync();

            return new AuthResponseDto
            {
                Token = newAccessToken,
                RefreshToken = newRefreshToken,ExpiryDate = user.RefreshTokenExpiryDate.Value,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            };
        }

        //=========================================
        // Change Password
        //=========================================
        public async Task<string> ChangePasswordAsync(
            ChangePasswordDto dto)
        {
            var user =
                await _repository.GetUserByEmailAsync(dto.Email);

            if (user == null)
            {
                return "User Not Found";
            }

            bool isPasswordCorrect = _passwordHasher.VerifyPassword(user.PasswordHash,dto.CurrentPassword);

            if (!isPasswordCorrect)
            {
                return "Current Password is Incorrect";
            }

            user.PasswordHash =_passwordHasher.HashPassword(dto.NewPassword);

            // Password change ke baad purana refresh token remove
            user.RefreshToken = null;
            user.RefreshTokenExpiryDate = null;

            await _repository.SaveChangesAsync();

            return "Password Changed Successfully";
        }

        //=========================================
        // Update Profile
        //=========================================
        public async Task<string> UpdateProfileAsync(UpdateProfileDto dto)
        {
            var user = await _repository.GetUserByIdAsync(dto.Id);

            if (user == null)
            {
                return "User Not Found";
            }

            var emailUser = await _repository.GetUserByEmailAsync(dto.Email);

            if (emailUser != null && emailUser.Id != user.Id)
            {
                return "Email already exists";
            }

            user.FullName = dto.FullName;
            user.Email = dto.Email;

            await _repository.UpdateUserAsync(user);
            await _repository.SaveChangesAsync();

            return "Profile Updated Successfully";
        }

        //=========================================
        // Logout
        //=========================================
        public async Task<string> LogoutAsync(
            string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return "Invalid Refresh Token";
            }

            var user =
                await _repository.GetUserByRefreshTokenAsync(
                    refreshToken);

            if (user == null)
            {
                return "Invalid Refresh Token";
            }

            user.RefreshToken = null;
            user.RefreshTokenExpiryDate = null;

            await _repository.SaveChangesAsync();

            return "Logout Successfully";
        }

        //=========================================
        // Generate Refresh Token
        //=========================================
        private string GenerateRefreshToken()
        {
            return Guid.NewGuid().ToString();
        }

        public async Task<string> VerifyEmailAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return "Verification token is required.";
            }

            var user =
                await _repository
                    .GetUserByVerificationTokenAsync(token);

            if (user == null)
            {
                return "Invalid verification token.";
            }

            if (user.IsEmailVerified)
            {
                return "Email is already verified.";
            }

            if (!user.EmailVerificationTokenExpiry.HasValue)
            {
                return "Verification token expiry was not found.";
            }

            if (user.EmailVerificationTokenExpiry.Value <
                DateTime.UtcNow)
            {
                return "Verification link has expired.";
            }

            user.IsEmailVerified = true;
            user.EmailVerificationToken = null;
            user.EmailVerificationTokenExpiry = null;

            await _repository.UpdateUserAsync(user);
            await _repository.SaveChangesAsync();

            return "Email verified successfully. You can now login.";
        }

        public async Task<string>
    ResendVerificationEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return "Email is required.";
            }

            email = email.Trim().ToLower();

            var user = await _repository.GetUserByEmailAsync(email);

            if (user == null)
            {
                return "User not found.";
            }

            if (user.IsEmailVerified)
            {
                return "Email is already verified.";
            }

            var newToken =
                Guid.NewGuid().ToString("N");

            user.EmailVerificationToken = newToken;

            user.EmailVerificationTokenExpiry =
                DateTime.UtcNow.AddHours(24);

            await _repository.UpdateUserAsync(user);
            await _repository.SaveChangesAsync();

            var verificationLink =
                $"https://localhost:7233/api/Auth/verify-email?token={newToken}";

                    var emailBody = $@"
                <div style='font-family:Arial,sans-serif;'>
                    <h2>Email Verification</h2>

                    <p>Hello {user.FullName},</p>

                    <p>
                        Click the button below to verify your email.
                    </p>

                    <a href='{verificationLink}'
                       style='display:inline-block;
                              padding:12px 20px;
                              background-color:#0d6efd;
                              color:white;
                              text-decoration:none;
                              border-radius:5px;'>

                        Verify Email
                    </a>

                    <p>
                        This link will expire after 24 hours.
                    </p>
                </div>";

            await _emailService.SendEmailAsync(
                user.Email,
                "Verify your EMS account",
                emailBody);

            return "Verification email sent successfully.";
        }


    }
}