using EmsApiSystem.DAL.Entities;
using EMSDAL.Entities;

namespace EMSDAL.Interfaces
{
    public interface IDashboardRepository
    {
        Task<int> TotalEmployeesAsync();

        Task<int> TotalDepartmentsAsync();

        Task<int> TotalDesignationsAsync();

        Task<int> EmployeesOnLeaveAsync();

        Task<int> PresentEmployeesAsync();

        Task<int> TodayAttendanceAsync();

        Task<int> TotalPayrollsAsync();

        Task<List<Employee>> GetEmployeesAsync();

        // Employees Per Department
        Task<List<DepartmentEmployeeCount>>
            EmployeesPerDepartmentAsync();

        // New Employees This Month
        Task<int> NewEmployeesThisMonthAsync();
    }
}