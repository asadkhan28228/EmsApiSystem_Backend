using EMSDAL.Entities;

namespace EMSDAL.Interfaces
{
    public interface IEmployeeDocumentRepository
    {
        Task AddAsync(EmployeeDocument document);

        Task<List<EmployeeDocument>> GetByEmployeeIdAsync(
            int employeeId);

        Task<EmployeeDocument?> GetByIdAsync(int id);

        Task DeleteAsync(EmployeeDocument document);

        Task SaveAsync();

        // Check Employee Existence
        Task<bool> EmployeeExistsAsync(int employeeId);

        // Get Existing Profile Pictures
        Task<List<EmployeeDocument>> GetProfilePicturesAsync(
            int employeeId);
    }
}