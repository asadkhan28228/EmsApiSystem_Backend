using EmsApiSystem.DAL.Entities;
using EMSDAL.Context;
using EMSDAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EMSDAL.Repositories
{
    public class PayrollRepository : IPayrollRepository
    {
        private readonly AppDbContext _context;

        public PayrollRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddPayrollAsync(Payroll payroll)
        {
            await _context.Payrolls.AddAsync(payroll);
        }

        public async Task<List<Payroll>> GetAllPayrollsAsync()
        {
            return await _context.Payrolls.Include(x => x.Employee)
                .ToListAsync();
        }

        public async Task<Payroll?> GetPayrollByIdAsync(int id)
        {
            return await _context.Payrolls
                .Include(x => x.Employee)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdatePayrollAsync(Payroll payroll)
        {
            _context.Payrolls.Update(payroll);
            await Task.CompletedTask;
        }

        public async Task DeletePayrollAsync(Payroll payroll)
        {
            _context.Payrolls.Remove(payroll);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<Payroll>> GetPayrollsByUserIdAsync(int userId)
        {
            return await _context.Payrolls
                .Include(x => x.Employee)
                .Where(x => x.Employee != null && x.Employee.UserId == userId)
                .ToListAsync();
        }
    }
}