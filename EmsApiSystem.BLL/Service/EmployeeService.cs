
using EmsApiSystem.BLL.Dto.Employee;
using EmsApiSystem.DAL.Entities;
using EMSBLL.Interfaces;
using EMSDAL.Interfaces;

namespace EMSBLL.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        private readonly IAuditService _auditService;

        public EmployeeService(
            IEmployeeRepository repository,
            IAuditService auditService)
        {
            _repository = repository;
            _auditService = auditService;
        }

        // Add Employee and Link Existing User
        public async Task<string> AddEmployeeAsync(AddEmployeeDto dto)
        {
            var email = dto.Email.Trim();

            var existingUser =
                await _repository.GetUserByEmailForLinkingAsync(email);

            if (existingUser != null)
            {
                if (existingUser.UserRole?.Name != "Employee")
                {
                    return "This email belongs to a non-employee account.";
                }

                if (existingUser.Employee != null)
                {
                    return "This user is already linked with an employee record.";
                }
            }

            Employee employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = email,
                Phone = dto.Phone,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                Salary = dto.Salary,
                DepartmentId = dto.DepartmentId,
                DesignationId = dto.DesignationId,
                UserId = existingUser?.Id
            };

            await _repository.AddEmployeeAsync(employee);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Create",
                "Employee",
                $"Employee '{employee.FirstName} {employee.LastName}' created.");

            return existingUser != null
                ? "Employee Added and User Account Linked Successfully"
                : "Employee Added Successfully";
        }

        // Get All Employees
        public async Task<List<EmployeeDto>> GetAllEmployeesAsync()
        {
            var employees = await _repository.GetAllEmployeesAsync();

            return employees.Select(x => new EmployeeDto
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email,
                Phone = x.Phone,
                DateOfBirth = x.DateOfBirth,
                Gender = x.Gender,
                Salary = x.Salary,
                DepartmentId = x.DepartmentId,
                DesignationId = x.DesignationId
            }).ToList();
        }

        // Get Employee By ID
        public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
        {
            var employee = await _repository.GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return null;
            }

            return new EmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Phone = employee.Phone,
                DateOfBirth = employee.DateOfBirth,
                Gender = employee.Gender,
                Salary = employee.Salary,
                DepartmentId = employee.DepartmentId,
                DesignationId = employee.DesignationId
            };
        }

        // Update Employee
        public async Task<string> UpdateEmployeeAsync(UpdateEmployeeDto dto)
        {
            var employee = await _repository.GetEmployeeByIdAsync(dto.Id);

            if (employee == null)
            {
                return "Employee Not Found";
            }

            employee.FirstName = dto.FirstName;
            employee.LastName = dto.LastName;
            employee.Email = dto.Email;
            employee.Phone = dto.Phone;
            employee.DateOfBirth = dto.DateOfBirth;
            employee.Gender = dto.Gender;
            employee.Salary = dto.Salary;
            employee.DepartmentId = dto.DepartmentId;
            employee.DesignationId = dto.DesignationId;

            await _repository.UpdateEmployeeAsync(employee);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Update",
                "Employee",
                $"Employee '{employee.FirstName} {employee.LastName}' updated.");

            return "Employee Updated Successfully";
        }

        // Delete Employee
        public async Task<string> DeleteEmployeeAsync(int id)
        {
            var employee = await _repository.GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return "Employee Not Found";
            }

            await _repository.DeleteEmployeeAsync(employee);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Delete",
                "Employee",
                $"Employee '{employee.FirstName} {employee.LastName}' deleted.");

            return "Employee Deleted Successfully";
        }

        // Search Employees
        public async Task<List<EmployeeDto>> SearchEmployeesAsync(
            EmployeeQueryDto dto)
        {
            var employees = await _repository.SearchEmployeesAsync(
                dto.Search,
                dto.DepartmentId,
                dto.DesignationId,
                dto.PageNumber,
                dto.PageSize,
                dto.SortBy,
                dto.SortOrder
            );

            return employees.Select(x => new EmployeeDto
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email,
                Phone = x.Phone,
                DateOfBirth = x.DateOfBirth,
                Gender = x.Gender,
                Salary = x.Salary,
                DepartmentId = x.DepartmentId,
                DesignationId = x.DesignationId
            }).ToList();
        }

        // Get Employee Count
        public async Task<int> GetEmployeeCountAsync(
            string? search,
            int? departmentId,
            int? designationId)
        {
            return await _repository.GetEmployeeCountAsync(
                search,
                departmentId,
                designationId);
        }
    }
}
