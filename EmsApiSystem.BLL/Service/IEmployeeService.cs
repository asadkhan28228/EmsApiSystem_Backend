using EmsApiSystem.BLL.Dto.Employee;

namespace EMSBLL.Interfaces
{
    public interface IEmployeeService
    {
        Task<string> AddEmployeeAsync(AddEmployeeDto dto);

        Task<List<EmployeeDto>> GetAllEmployeesAsync();

        Task<EmployeeDto?> GetEmployeeByIdAsync(int id);

        Task<string> UpdateEmployeeAsync(UpdateEmployeeDto dto);

        Task<string> DeleteEmployeeAsync(int id);

        Task<List<EmployeeDto>> SearchEmployeesAsync(EmployeeQueryDto dto);

        Task<int> GetEmployeeCountAsync(
            string? search,
            int? departmentId,
            int? designationId);

     
    }


}