using Microsoft.EntityFrameworkCore;
using EmsApiSystem.DAL.Entities;
using EMSDAL.Context;
using EMSDAL.Interfaces;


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

        public async Task DeleteEmployeeAsync(Employee employee)
        {
            _context.Employees.Remove(employee);

            await Task.CompletedTask;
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
            int pageSize)
        {
            var query = _context.Employees
                .Include(x => x.Department)
                .Include(x => x.Designation)
                .AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    x.FirstName.Contains(search) ||
                    x.LastName.Contains(search) ||
                    x.Email.Contains(search));
            }

            // Department Filter
            if (departmentId.HasValue)
            {
                query = query.Where(x => x.DepartmentId == departmentId);
            }

            // Designation Filter
            if (designationId.HasValue)
            {
                query = query.Where(x => x.DesignationId == designationId);
            }
      
            // Pagination
            query = query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

            return await query.ToListAsync();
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
                query = query.Where(x => x.DepartmentId == departmentId);
            }

            if (designationId.HasValue)
            {
                query = query.Where(x => x.DesignationId == designationId);
            }

            return await query.CountAsync();
        }



    }
}