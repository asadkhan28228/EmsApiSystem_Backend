
using EMSBLL.Dto;

namespace EMSBLL.Interfaces
{
    public interface IAuditService
    {
        Task AddAuditAsync(
            string action,
            string module,
            string description);

        Task<List<AuditLogDto>> GetAllAsync();
    }
}
