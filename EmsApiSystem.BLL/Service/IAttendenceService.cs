using System;
using System.Collections.Generic;
using System.Text;

using EmsApiSystem.BLL.Dto.Attendance;

namespace EMSBLL.Interfaces
{
    public interface IAttendanceService
    {
        Task<string> CheckInAsync(CheckInDto dto);

        Task<string> CheckOutAsync(int employeeId);

        Task<List<AttendanceDto>> GetAllAttendanceAsync();

        Task<List<AttendanceDto>> GetEmployeeAttendanceAsync(int employeeId);

        Task<List<AttendanceDto>> GetTodayAttendanceAsync();
    }
}