using System.ComponentModel.DataAnnotations;

namespace EmsApiSystem.BLL.Dto.Authentication
{
    public class ResendVerificationEmailDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}