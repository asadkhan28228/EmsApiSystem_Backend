namespace EmsApiSystem.BLL.Dto.Authentication
{
    public class UpdateProfileDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}