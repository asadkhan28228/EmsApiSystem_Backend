namespace EMSDAL.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;

        public string Module { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime ActionDate { get; set; } = DateTime.Now;

        public string IpAddress { get; set; } = string.Empty;
    }
}