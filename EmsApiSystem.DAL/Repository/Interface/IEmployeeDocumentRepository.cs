using EMSDAL.Entities;

namespace EMSDAL.Interfaces
{
    public interface IEmployeeDocumentRepository
    {
        Task AddAsync(EmployeeDocument document);
        Task<List<EmployeeDocument>> GetByEmployeeIdAsync(int employeeId);
        Task<EmployeeDocument?> GetByIdAsync(int id);
        Task DeleteAsync(EmployeeDocument document);
        Task SaveAsync();
    }
}