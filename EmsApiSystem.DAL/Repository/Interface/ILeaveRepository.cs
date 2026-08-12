using System;
using System.Collections.Generic;
using System.Text;

using EmsApiSystem.DAL.Entities;

namespace EMSDAL.Interfaces
{
    public interface ILeaveRepository
    {
        Task AddLeaveAsync(Leave leave);

        Task<List<Leave>> GetAllLeavesAsync();

        Task<Leave?> GetLeaveByIdAsync(int id);

        Task UpdateLeaveAsync(Leave leave);

        Task DeleteLeaveAsync(Leave leave);

        Task SaveChangesAsync();
    }
}