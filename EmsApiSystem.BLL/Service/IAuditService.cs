using EMSBLL.Dto;

namespace EMSBLL.Interfaces
{
    public interface IAuditService
    {
        Task AddAuditAsync(
            string userName,
            string action,
            string module,
            string description,
            string ipAddress);

        Task<List<AuditLogDto>> GetAllAsync();
    }
}