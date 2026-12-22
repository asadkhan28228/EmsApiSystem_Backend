using EmsApiSystem.DAL.Entities;

namespace EMSDAL.Entities
{
    public class EmployeeDocument
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public string OriginalName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public DateTime UploadDate { get; set; }

        // Profile Picture
        public bool IsProfilePicture { get; set; } = false;

        // Navigation Property
        public Employee Employee { get; set; } = null!;
    }
}