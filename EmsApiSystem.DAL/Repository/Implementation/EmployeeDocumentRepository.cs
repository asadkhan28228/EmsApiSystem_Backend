using EMSDAL.Context;
using EMSDAL.Entities;
using EMSDAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EMSDAL.Repositories
{
    public class EmployeeDocumentRepository : IEmployeeDocumentRepository
    {
        private readonly AppDbContext _context;

        public EmployeeDocumentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(EmployeeDocument document)
        {
            await _context.EmployeeDocuments.AddAsync(document);
        }

        public async Task<List<EmployeeDocument>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.EmployeeDocuments
                .Where(x => x.EmployeeId == employeeId)
                .ToListAsync();
        }

        public async Task<EmployeeDocument?> GetByIdAsync(int id)
        {
            return await _context.EmployeeDocuments
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task DeleteAsync(EmployeeDocument document)
        {
            _context.EmployeeDocuments.Remove(document);
            await Task.CompletedTask; 
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}