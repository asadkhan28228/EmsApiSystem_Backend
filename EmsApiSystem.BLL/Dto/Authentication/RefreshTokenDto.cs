using System.ComponentModel.DataAnnotations;

namespace EmsApiSystem.BLL.Dto.Authentication
{
    public class RefreshTokenDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}