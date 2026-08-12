namespace EMSBLL.Dto
{
    public class AuditLogDto
    {
        public int Id { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public string Module { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime ActionDate { get; set; }

        public string IpAddress { get; set; } = string.Empty;
    }
}