using EMSDAL.Entities;

namespace EMSDAL.Interfaces
{
    public interface IAuditRepository
    {
        Task AddAsync(AuditLog auditLog);

        Task<List<AuditLog>> GetAllAsync();

        Task SaveAsync();
    }
}