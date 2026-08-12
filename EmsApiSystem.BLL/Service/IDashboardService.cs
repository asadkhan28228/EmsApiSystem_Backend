using EmsApiSystem.BLL.Dto.Dashboard;

namespace EMSBLL.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardAsync();
    }
}