
using EmsApiSystem.DAL.Entities;

namespace EMSDAL.Interfaces
{
    public interface IEmployeeRepository
    {
        Task AddEmployeeAsync(Employee employee);

        Task<List<Employee>> GetAllEmployeesAsync();

        Task<Employee?> GetEmployeeByIdAsync(int id);

        Task UpdateEmployeeAsync(Employee employee);

        Task DeleteEmployeeAsync(Employee employee);

        // Find registered user and existing employee relationship
        Task<EMSDAL.Entities.User?> GetUserByEmailForLinkingAsync(
            string email);

        Task<int> GetEmployeeCountAsync(
            string? search,
            int? departmentId,
            int? designationId);

        Task<List<Employee>> SearchEmployeesAsync(
            string? search,
            int? departmentId,
            int? designationId,
            int pageNumber,
            int pageSize,
            string sortBy,
            string sortOrder);

        Task SaveChangesAsync();
    }
}
