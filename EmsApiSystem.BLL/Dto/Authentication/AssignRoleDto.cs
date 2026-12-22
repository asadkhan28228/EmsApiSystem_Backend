using System.ComponentModel.DataAnnotations;

namespace EmsApiSystem.BLL.Dto.Authentication
{
    public class AssignRoleDto
    {
        [Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [Required]
        public string Role { get; set; } = string.Empty;
    }
}