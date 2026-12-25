
using EmsApiSystem.BLL.Dto.Authentication;
using EmsApiSystem.BLL.Model;
using EMSBLL.Interfaces;
using EMSDAL.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        //=========================================
        // Register
        //=========================================
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);

            if (result != "User Registered Successfully")
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = result,
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = result,
                Data = null
            });
        }

        //=========================================
        // Login
        //=========================================
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            if (result == null)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid email or password.",
                    Data = null
                });
            }

            return Ok(new ApiResponse<AuthResponseDto>
            {
                Success = true,
                Message = "Login Successfully",
                Data = result
            });
        }

        //=========================================
        // Logout
        //=========================================
        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<IActionResult> Logout(RefreshTokenDto dto)
        {
            var result = await _authService
                .LogoutAsync(dto.RefreshToken);

            if (result != "Logout Successfully")
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = result,
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = result,
                Data = null
            });
        }

        //=========================================
        // Assign Role - Admin Only
        //=========================================
        [HttpPut("assign-role")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> AssignRole(AssignRoleDto dto)
        {
            var result = await _authService.AssignRoleAsync(dto);

            if (result == "User Not Found")
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = result,
                    Data = null
                });
            }

            if (result != "Role Assigned Successfully")
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = result,
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = result,
                Data = null
            });
        }

        //=========================================
        // Change Password
        //=========================================
        [HttpPost("change-password")]
        [Authorize(Roles = Roles.Admin + "," +
                           Roles.HR + "," +
                           Roles.Employee)]
        public async Task<IActionResult> ChangePassword(
            ChangePasswordDto dto)
        {
            var userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            if (!int.TryParse(userId, out int loggedInUserId)
                || loggedInUserId <= 0)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid user identity.",
                    Data = null
                });
            }

            var result = await _authService
                .ChangePasswordAsync(loggedInUserId, dto);

            if (result == "User Not Found")
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Message = result,
                    Data = null
                });
            }

            if (result != "Password Changed Successfully")
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = result,
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = result,
                Data = null
            });
        }

        //=========================================
        // Update Own Profile
        //=========================================
        [HttpPut("update-profile")]
        [Authorize(Roles = Roles.Admin + "," +
                           Roles.HR + "," +
                           Roles.Employee)]
        public async Task<IActionResult> UpdateProfile(
            UpdateProfileDto dto)
        {
            var userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            if (!int.TryParse(userId, out int loggedInUserId)
                || loggedInUserId <= 0)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid user identity.",
                    Data = null
                });
            }

            if (dto.Id != loggedInUserId)
            {
                return StatusCode(403, new ApiResponse<object>
                {
                    Success = false,
                    Message = "You can only update your own profile.",
                    Data = null
                });
            }

            var result = await _authService
                .UpdateProfileAsync(dto);

            if (result == "User Not Found")
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = result,
                    Data = null
                });
            }

            if (result != "Profile Updated Successfully")
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = result,
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = result,
                Data = null
            });
        }

        //=========================================
        // Refresh Token
        //=========================================
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken(
            RefreshTokenDto dto)
        {
            var result = await _authService
                .RefreshTokenAsync(dto.RefreshToken);

            if (result == null)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid or expired refresh token.",
                    Data = null
                });
            }

            return Ok(new ApiResponse<AuthResponseDto>
            {
                Success = true,
                Message = "Token Refreshed Successfully",
                Data = result
            });
        }

        //=========================================
        // Forgot Password
        //=========================================
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(
            ForgotPasswordDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.Email))
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Email is required.",
                    Data = null
                });
            }

            var result = await _authService
                .ForgotPasswordAsync(dto);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = result,
                Data = null
            });
        }
        //=========================================
        // Verify Password Reset OTP
        //=========================================
        [HttpPost("verify-otp")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyPasswordResetOtp(
            VerifyPasswordResetOtpDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Otp))
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Email and OTP are required.",
                    Data = null
                });
            }

            var result = await _authService
                .VerifyPasswordResetOtpAsync(dto.Email, dto.Otp);

            if (result != "OTP Verified Successfully")
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = result,
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = result,
                Data = null
            });
        }
        //=========================================
        // Reset Password
        //=========================================
        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(
            ResetPasswordDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Token) ||
                string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Email, token and new password are required.",
                    Data = null
                });
            }

            var result = await _authService
                .ResetPasswordAsync(dto);

            if (result != "Password Reset Successfully")
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = result,
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = result,
                Data = null
            });
        }
    }
}
