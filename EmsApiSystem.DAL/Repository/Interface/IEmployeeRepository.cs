using EmsApiSystem.DAL.Entities;

using Microsoft.EntityFrameworkCore;

namespace EMSDAL.Interfaces
{
    public interface IEmployeeRepository
    {
        Task AddEmployeeAsync(Employee employee);

        Task<List<Employee>> GetAllEmployeesAsync();

        Task<Employee?> GetEmployeeByIdAsync(int id);

        Task UpdateEmployeeAsync(Employee employee);

        Task DeleteEmployeeAsync(Employee employee);

        Task<int> GetEmployeeCountAsync(
            string? search,
            int? departmentId,
            int? designationId);

        Task<List<Employee>> SearchEmployeesAsync(
            string? search,
            int? departmentId,
            int? designationId,
            int pageNumber,
            int pageSize);
        Task SaveChangesAsync();


    }
}