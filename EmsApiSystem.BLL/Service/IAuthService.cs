using EmsApiSystem.BLL.Dto.Authentication;

namespace EMSBLL.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterDto dto);

        Task<AuthResponseDto?> LoginAsync(LoginDto dto);

        Task<AuthResponseDto?> RefreshTokenAsync(string refreshToken);

        Task<string> ChangePasswordAsync(ChangePasswordDto dto);

        Task<string> UpdateProfileAsync(UpdateProfileDto dto);

        Task<string> LogoutAsync(string refreshToken);

        Task<string> VerifyEmailAsync(string token);

        Task<string> ResendVerificationEmailAsync(string email);
    }
}