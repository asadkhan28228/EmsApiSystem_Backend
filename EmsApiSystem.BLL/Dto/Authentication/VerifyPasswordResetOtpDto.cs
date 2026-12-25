using System.ComponentModel.DataAnnotations;

namespace EmsApiSystem.BLL.Dto.Authentication
{
    public class VerifyPasswordResetOtpDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(5, MinimumLength = 5)]
        public string Otp { get; set; } = string.Empty;
    }
}