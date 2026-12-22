
using Microsoft.EntityFrameworkCore;
using EmsApiSystem.DAL.Entities;
using EMSDAL.Context;
using EMSDAL.Interfaces;
using EMSDAL.Entities;

namespace EMSDAL.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddEmployeeAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
        }

        // Find registered user for Employee linking
        public async Task<User?> GetUserByEmailForLinkingAsync(
            string email)
        {
            return await _context.Users
                .IgnoreQueryFilters()
                .Include(x => x.UserRole)
                .Include(x => x.Employee)
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            _context.Employees.Update(employee);

            await Task.CompletedTask;
        }

        public Task DeleteEmployeeAsync(Employee employee)
        {
            employee.IsDeleted = true;

            employee.DeletedAt = DateTime.UtcNow;

            _context.Employees.Update(employee);

            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<Employee>> SearchEmployeesAsync(
            string? search,
            int? departmentId,
            int? designationId,
            int pageNumber,
            int pageSize,
            string sortBy,
            string sortOrder)
        {
            var query = _context.Employees
                .Include(x => x.Department)
                .Include(x => x.Designation)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.FirstName.Contains(search) ||
                    x.LastName.Contains(search) ||
                    x.Email.Contains(search));
            }

            if (departmentId.HasValue)
            {
                query = query.Where(x =>
                    x.DepartmentId == departmentId);
            }

            if (designationId.HasValue)
            {
                query = query.Where(x =>
                    x.DesignationId == designationId);
            }

            bool descending = string.Equals(
                sortOrder,
                "desc",
                StringComparison.OrdinalIgnoreCase);

            IOrderedQueryable<Employee> orderedQuery =
                sortBy?.Trim().ToLowerInvariant() switch
                {
                    "firstname" => descending
                        ? query.OrderByDescending(x => x.FirstName)
                        : query.OrderBy(x => x.FirstName),

                    "lastname" => descending
                        ? query.OrderByDescending(x => x.LastName)
                        : query.OrderBy(x => x.LastName),

                    "email" => descending
                        ? query.OrderByDescending(x => x.Email)
                        : query.OrderBy(x => x.Email),

                    "salary" => descending
                        ? query.OrderByDescending(x => x.Salary)
                        : query.OrderBy(x => x.Salary),

                    "dateofbirth" => descending
                        ? query.OrderByDescending(x => x.DateOfBirth)
                        : query.OrderBy(x => x.DateOfBirth),

                    "departmentid" => descending
                        ? query.OrderByDescending(x => x.DepartmentId)
                        : query.OrderBy(x => x.DepartmentId),

                    "designationid" => descending
                        ? query.OrderByDescending(x => x.DesignationId)
                        : query.OrderBy(x => x.DesignationId),

                    _ => descending
                        ? query.OrderByDescending(x => x.Id)
                        : query.OrderBy(x => x.Id)
                };

            pageSize = Math.Clamp(pageSize, 1, 100);

            pageNumber = Math.Clamp(
                pageNumber, 1, int.MaxValue / pageSize);

            return await orderedQuery
                .ThenBy(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetEmployeeCountAsync(
            string? search,
            int? departmentId,
            int? designationId)
        {
            var query = _context.Employees.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.FirstName.Contains(search) ||
                    x.LastName.Contains(search) ||
                    x.Email.Contains(search));
            }

            if (departmentId.HasValue)
            {
                query = query.Where(x =>
                    x.DepartmentId == departmentId);
            }

            if (designationId.HasValue)
            {
                query = query.Where(x =>
                    x.DesignationId == designationId);
            }

            return await query.CountAsync();
        }
    }
}
