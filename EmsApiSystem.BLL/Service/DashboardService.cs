using EmsApiSystem.BLL.Dto.Dashboard;
using EmsApiSystem.BLL.Dto.Employee;
using EMSBLL.Interfaces;
using EMSDAL.Interfaces;
using System.Linq;

namespace EMSBLL.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _repository;

        public DashboardService(IDashboardRepository repository)
        {
            _repository = repository;
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var employees = await _repository.GetEmployeesAsync();

            return new DashboardDto
            {
                TotalEmployees = await _repository.TotalEmployeesAsync(),
                TotalDepartments = await _repository.TotalDepartmentsAsync(),
                TotalDesignations = await _repository.TotalDesignationsAsync(),
                EmployeesOnLeave = await _repository.EmployeesOnLeaveAsync(),
                PresentEmployees = await _repository.PresentEmployeesAsync(),
                TodayAttendance = await _repository.TodayAttendanceAsync(),
                TotalPayrolls = await _repository.TotalPayrollsAsync(),

                Employees = employees.Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Phone = e.Phone,
                    DateOfBirth = e.DateOfBirth,
                    Gender = e.Gender,
                    Salary = e.Salary,
                    DepartmentId = e.DepartmentId,
                    DesignationId = e.DesignationId
                }).ToList()
            };
        }
    }
}