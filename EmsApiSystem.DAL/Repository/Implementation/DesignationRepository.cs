using EmsApiSystem.DAL.Entities;
using EMSDAL.Context;
using EMSDAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EMSDAL.Repositories
{
    public class DesignationRepository : IDesignationRepository
    {
        private readonly AppDbContext _context;

        public DesignationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddDesignationAsync(Designation designation)
        {
            await _context.Designations.AddAsync(designation);
        }

        public async Task<List<Designation>> GetAllDesignationsAsync()
        {
            return await _context.Designations
                .Include(x => x.Department)
                .ToListAsync();
        }

        public async Task<Designation?> GetDesignationByIdAsync(int id)
        {
            return await _context.Designations
                .Include(x => x.Department)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateDesignationAsync(Designation designation)
        {
            _context.Designations.Update(designation);
            await Task.CompletedTask;
        }

        public async Task DeleteDesignationAsync(Designation designation)
        {
            _context.Designations.Remove(designation);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}