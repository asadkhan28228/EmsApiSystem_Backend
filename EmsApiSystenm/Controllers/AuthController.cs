using EmsApiSystem.BLL.Dto.Authentication;
using Microsoft.AspNetCore.Authorization;
using EMSBLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            if (result == null)
            {
                return BadRequest("Invaid username or password !");
            }

            return Ok(result);
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var result = await _authService.ChangePasswordAsync(dto);

            return Ok(result);
        }
        [HttpPut("update-profile")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto)
        {
            var result = await _authService.UpdateProfileAsync(dto);

            return Ok(result);
        }

        //=========================================
        // Verify Email
        //=========================================
        [HttpGet("verify-email")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyEmail(
            [FromQuery] string token)
        {
            var result = await _authService.VerifyEmailAsync(token);

            if (result.Contains("successfully") || result.Contains("already verified"))
            {
                return Ok(new
                {
                    Message = result
                });
            }

            return BadRequest(new
            {
                Message = result
            });
        }
    }

}