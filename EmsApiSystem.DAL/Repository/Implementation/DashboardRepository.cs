using EMSDAL.Context;
using EMSDAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using EmsApiSystem.DAL.Entities;
using Microsoft.EntityFrameworkCore;


namespace EMSDAL.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly AppDbContext _context;

        public DashboardRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> TotalEmployeesAsync()
        {
            return await _context.Employees.CountAsync();
        }

        public async Task<int> TotalDepartmentsAsync()
        {
            return await _context.Departments.CountAsync();
        }

        public async Task<int> TotalDesignationsAsync()
        {
            return await _context.Designations.CountAsync();
        }

        public async Task<int> EmployeesOnLeaveAsync()
        {
            return await _context.Leaves.CountAsync(x => x.Status == "Approved");
        }

        public async Task<int> PresentEmployeesAsync()
        {
            return await _context.Attendances.CountAsync(x =>
                x.Date.Date == DateTime.Today &&
                x.Status == "Present");
        }

        public async Task<int> TodayAttendanceAsync()
        {
            return await _context.Attendances.CountAsync(x =>
                x.Date.Date == DateTime.Today);
        }

        public async Task<int> TotalPayrollsAsync()
        {
            return await _context.Payrolls.CountAsync();
        }

        public async Task<List<Employee>> GetEmployeesAsync()
        {
            return await _context.Employees
                .Select(e => new Employee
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
                })
                .ToListAsync();
        }

    }
}