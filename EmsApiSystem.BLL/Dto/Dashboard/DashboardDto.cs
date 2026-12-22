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

        // New Employees This Month
        public int NewEmployeesThisMonth { get; set; }

        // Employees Per Department
        public List<DepartmentEmployeeCountDto>
            EmployeesPerDepartment
        { get; set; } = new();

        public List<EmployeeDto> Employees { get; set; } = new();
    }
}