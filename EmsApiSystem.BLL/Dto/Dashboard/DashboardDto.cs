using EmsApiSystem.BLL.Dto.Employee;
using System.Collections.Generic;

namespace EmsApiSystem.BLL.Dto.Dashboard
{
    public class DashboardDto
    {
        public int TotalEmployees { get; set; }

        public int TotalDepartments { get; set; }

        public int TotalDesignations { get; set; }

        public int EmployeesOnLeave { get; set; }

        public int PresentEmployees { get; set; }

        public int TodayAttendance { get; set; }

        public int TotalPayrolls { get; set; }

        public List<EmployeeDto> Employees { get; set; } = new();

    }
}