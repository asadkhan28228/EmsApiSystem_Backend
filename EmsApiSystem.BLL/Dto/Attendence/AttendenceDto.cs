using System;
using System.Collections.Generic;
using System.Text;
namespace EmsApiSystem.BLL.Dto.Attendance
{
    public class AttendanceDto
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public DateTime Date { get; set; }

        public DateTime? CheckIn { get; set; }

        public DateTime? CheckOut { get; set; }

        public double TotalHours { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}