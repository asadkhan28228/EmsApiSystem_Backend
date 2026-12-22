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

            var departmentCounts =
                await _repository.EmployeesPerDepartmentAsync();

            return new DashboardDto
            {
                TotalEmployees =
                    await _repository.TotalEmployeesAsync(),

                TotalDepartments =
                    await _repository.TotalDepartmentsAsync(),

                TotalDesignations =
                    await _repository.TotalDesignationsAsync(),

                EmployeesOnLeave =
                    await _repository.EmployeesOnLeaveAsync(),

                PresentEmployees =
                    await _repository.PresentEmployeesAsync(),

                TodayAttendance =
                    await _repository.TodayAttendanceAsync(),

                TotalPayrolls =
                    await _repository.TotalPayrollsAsync(),

                // New Employees This Month
                NewEmployeesThisMonth =
                    await _repository.NewEmployeesThisMonthAsync(),

                // Employees Per Department
                EmployeesPerDepartment = departmentCounts
                    .Select(d => new DepartmentEmployeeCountDto
                    {
                        DepartmentId = d.DepartmentId,
                        DepartmentName = d.DepartmentName,
                        EmployeeCount = d.EmployeeCount
                    }).ToList(),

                // Employee Details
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