
using EmsApiSystem.BLL.Dto.Authentication;

namespace EMSBLL.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterDto dto);


        Task<AuthResponseDto?> LoginAsync(LoginDto dto);

        Task<AuthResponseDto?> RefreshTokenAsync(string refreshToken);

        Task<string> ChangePasswordAsync(int userId, ChangePasswordDto dto);

        Task<string> UpdateProfileAsync(UpdateProfileDto dto);

        Task<string> LogoutAsync(string refreshToken);

        Task<string> AssignRoleAsync(AssignRoleDto dto);

        Task<string> ForgotPasswordAsync(ForgotPasswordDto dto);

        Task<string> ResetPasswordAsync(ResetPasswordDto dto);
        Task<string> VerifyPasswordResetOtpAsync(
    string email,
    string otp);
    }
}
