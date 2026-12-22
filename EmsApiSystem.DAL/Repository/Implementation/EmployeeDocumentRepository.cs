using EMSDAL.Context;
using EMSDAL.Entities;
using EMSDAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EMSDAL.Repositories
{
    public class EmployeeDocumentRepository
        : IEmployeeDocumentRepository
    {
        private readonly AppDbContext _context;

        public EmployeeDocumentRepository(AppDbContext context)
        {
            _context = context;
        }

        // Add Document
        public async Task AddAsync(EmployeeDocument document)
        {
            await _context.EmployeeDocuments.AddAsync(document);
        }

        // Get Employee Documents
        public async Task<List<EmployeeDocument>>
            GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.EmployeeDocuments
                .Where(x => x.EmployeeId == employeeId)
                .ToListAsync();
        }

        // Get Document By ID
        public async Task<EmployeeDocument?> GetByIdAsync(int id)
        {
            return await _context.EmployeeDocuments
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // Delete Document
        public async Task DeleteAsync(EmployeeDocument document)
        {
            _context.EmployeeDocuments.Remove(document);

            await Task.CompletedTask;
        }

        // Check Employee Existence
        public async Task<bool> EmployeeExistsAsync(int employeeId)
        {
            return await _context.Employees
                .AnyAsync(x => x.Id == employeeId);
        }

        // Get Existing Profile Pictures
        public async Task<List<EmployeeDocument>>
            GetProfilePicturesAsync(int employeeId)
        {
            return await _context.EmployeeDocuments
                .Where(x => x.EmployeeId == employeeId
                         && x.IsProfilePicture)
                .ToListAsync();
        }

        // Save Changes
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}