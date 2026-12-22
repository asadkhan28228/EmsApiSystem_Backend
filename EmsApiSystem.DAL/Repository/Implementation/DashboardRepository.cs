using EMSDAL.Context;
using EMSDAL.Interfaces;
using EMSDAL.Entities;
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

        // Total Employees
        public async Task<int> TotalEmployeesAsync()
        {
            return await _context.Employees.CountAsync();
        }

        // Total Departments
        public async Task<int> TotalDepartmentsAsync()
        {
            return await _context.Departments.CountAsync();
        }

        // Total Designations
        public async Task<int> TotalDesignationsAsync()
        {
            return await _context.Designations.CountAsync();
        }

        // Employees Currently On Leave
        public async Task<int> EmployeesOnLeaveAsync()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            return await _context.Leaves
                .Where(x =>
                    x.Status == "Approved" &&
                    x.FromDate < tomorrow &&
                    x.ToDate >= today &&
                    _context.Employees.Any(e => e.Id == x.EmployeeId))
                .Select(x => x.EmployeeId)
                .Distinct()
                .CountAsync();
        }

        // Present Employees
        public async Task<int> PresentEmployeesAsync()
        {
            return await _context.Attendances.CountAsync(x =>
                x.Date.Date == DateTime.Today &&
                x.Status == "Present");
        }

        // Today Attendance
        public async Task<int> TodayAttendanceAsync()
        {
            return await _context.Attendances.CountAsync(x =>
                x.Date.Date == DateTime.Today);
        }

        // Total Payrolls
        public async Task<int> TotalPayrollsAsync()
        {
            return await _context.Payrolls.CountAsync();
        }

        // Employees Per Department
        public async Task<List<DepartmentEmployeeCount>>
            EmployeesPerDepartmentAsync()
        {
            return await _context.Departments
                .AsNoTracking()
                .Select(d => new DepartmentEmployeeCount
                {
                    DepartmentId = d.Id,
                    DepartmentName = d.DepartmentName,

                    EmployeeCount = _context.Employees
                        .Count(e => e.DepartmentId == d.Id)
                })
                .OrderBy(d => d.DepartmentName)
                .ToListAsync();
        }

        // New Employees This Month
        public async Task<int> NewEmployeesThisMonthAsync()
        {
            var now = DateTime.UtcNow;

            var startOfMonth = new DateTime(
                now.Year,
                now.Month,
                1,
                0, 0, 0,
                DateTimeKind.Utc);

            var nextMonth = startOfMonth.AddMonths(1);

            return await _context.Employees.CountAsync(e =>
                e.CreatedAt >= startOfMonth &&
                e.CreatedAt < nextMonth);
        }

        // Get All Employees
        public async Task<List<Employee>> GetEmployeesAsync()
        {
            return await _context.Employees
                .AsNoTracking()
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