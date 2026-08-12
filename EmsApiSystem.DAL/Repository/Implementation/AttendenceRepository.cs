using System;
using System.Collections.Generic;
using System.Text;

using EmsApiSystem.DAL.Entities;
using EMSDAL.Context;
using EMSDAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EMSDAL.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly AppDbContext _context;

        public AttendanceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task CheckInAsync(Attendance attendance)
        {
            await _context.Attendances.AddAsync(attendance);
        }

        public async Task<List<Attendance>> GetAllAttendanceAsync()
        {
            return await _context.Attendances
                .Include(x => x.Employee)
                .ToListAsync();
        }

        public async Task<List<Attendance>> GetEmployeeAttendanceAsync(int employeeId)
        {
            return await _context.Attendances
                .Include(x => x.Employee)
                .Where(x => x.EmployeeId == employeeId)
                .ToListAsync();
        }

        public async Task<Attendance?> GetTodayAttendanceAsync(int employeeId)
        {
            return await _context.Attendances
                .FirstOrDefaultAsync(x =>
                    x.EmployeeId == employeeId &&
                    x.Date.Date == DateTime.Today);
        }

        public async Task UpdateAttendanceAsync(Attendance attendance)
        {
            _context.Attendances.Update(attendance);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}