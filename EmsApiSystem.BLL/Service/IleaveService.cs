using System;
using System.Collections.Generic;
using System.Text;
using EmsApiSystem.BLL.Dto.Leave;

namespace EMSBLL.Interfaces
{
    public interface ILeaveService
    {
        Task<string> ApplyLeaveAsync(AddLeaveDto dto);

        Task<List<LeaveDto>> GetAllLeavesAsync();

        Task<LeaveDto?> GetLeaveByIdAsync(int id);

        Task<string> UpdateLeaveAsync(UpdateLeaveDto dto);

        Task<string> DeleteLeaveAsync(int id);

        Task<string> ApproveLeaveAsync(int id);

        Task<string> RejectLeaveAsync(int id);
    }
}