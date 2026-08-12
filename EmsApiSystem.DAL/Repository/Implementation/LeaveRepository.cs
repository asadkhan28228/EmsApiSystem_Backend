using System;
using System.Collections.Generic;
using System.Text;

using EmsApiSystem.DAL.Entities;
using EMSDAL.Context;
using EMSDAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EMSDAL.Repositories
{
    public class LeaveRepository : ILeaveRepository
    {
        private readonly AppDbContext _context;

        public LeaveRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddLeaveAsync(Leave leave)
        {
            await _context.Leaves.AddAsync(leave);
        }

        public async Task<List<Leave>> GetAllLeavesAsync()
        {
            return await _context.Leaves
                .Include(x => x.Employee)
                .ToListAsync();
        }

        public async Task<Leave?> GetLeaveByIdAsync(int id)
        {
            return await _context.Leaves
                .Include(x => x.Employee)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateLeaveAsync(Leave leave)
        {
            _context.Leaves.Update(leave);
            await Task.CompletedTask;
        }

        public async Task DeleteLeaveAsync(Leave leave)
        {
            _context.Leaves.Remove(leave);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}