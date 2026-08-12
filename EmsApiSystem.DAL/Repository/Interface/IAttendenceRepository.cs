using System;
using System.Collections.Generic;
using System.Text;

using EmsApiSystem.DAL.Entities;

namespace EMSDAL.Interfaces
{
    public interface IAttendanceRepository
    {
        Task CheckInAsync(Attendance attendance);

        Task<List<Attendance>> GetAllAttendanceAsync();

        Task<List<Attendance>> GetEmployeeAttendanceAsync(int employeeId);

        Task<Attendance?> GetTodayAttendanceAsync(int employeeId);

        Task UpdateAttendanceAsync(Attendance attendance);

        Task SaveChangesAsync();
    }
}