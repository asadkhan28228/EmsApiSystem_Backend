
using EmsApiSystem.BLL.Dto.Leave;
using EmsApiSystem.DAL.Entities;
using EMSBLL.Interfaces;
using EMSDAL.Interfaces;

namespace EMSBLL.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly ILeaveRepository _repository;
        private readonly IAuditService _auditService;

        public LeaveService(
            ILeaveRepository repository,
            IAuditService auditService)
        {
            _repository = repository;
            _auditService = auditService;
        }

        public async Task<string> ApplyLeaveAsync(AddLeaveDto dto)
        {
            Leave leave = new Leave
            {
                EmployeeId = dto.EmployeeId,
                FromDate = dto.FromDate,
                ToDate = dto.ToDate,
                Reason = dto.Reason,
                Status = "Pending"
            };

            await _repository.AddLeaveAsync(leave);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Create",
                "Leave",
                $"Leave application created for Employee ID {leave.EmployeeId}.");

            return "Leave Applied Successfully";
        }

        public async Task<List<LeaveDto>> GetAllLeavesAsync()
        {
            var leaves = await _repository.GetAllLeavesAsync();

            return leaves.Select(x => new LeaveDto
            {
                Id = x.Id,
                EmployeeName = x.Employee!.FirstName + " " + x.Employee.LastName,
                FromDate = x.FromDate,
                ToDate = x.ToDate,
                Reason = x.Reason,
                Status = x.Status
            }).ToList();
        }

        public async Task<LeaveDto?> GetLeaveByIdAsync(int id)
        {
            var leave = await _repository.GetLeaveByIdAsync(id);

            if (leave == null)
                return null;

            return new LeaveDto
            {
                Id = leave.Id,
                EmployeeName = leave.Employee!.FirstName + " " + leave.Employee.LastName,
                FromDate = leave.FromDate,
                ToDate = leave.ToDate,
                Reason = leave.Reason,
                Status = leave.Status
            };
        }

        public async Task<string> UpdateLeaveAsync(UpdateLeaveDto dto)
        {
            var leave = await _repository.GetLeaveByIdAsync(dto.Id);

            if (leave == null)
                return "Leave Not Found";

            leave.FromDate = dto.FromDate;
            leave.ToDate = dto.ToDate;
            leave.Reason = dto.Reason;

            await _repository.UpdateLeaveAsync(leave);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Update",
                "Leave",
                $"Leave ID {leave.Id} updated.");

            return "Leave Updated Successfully";
        }

        public async Task<string> DeleteLeaveAsync(int id)
        {
            var leave = await _repository.GetLeaveByIdAsync(id);

            if (leave == null)
                return "Leave Not Found";

            await _repository.DeleteLeaveAsync(leave);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Delete",
                "Leave",
                $"Leave ID {id} deleted.");

            return "Leave Deleted Successfully";
        }

        public async Task<string> ApproveLeaveAsync(int id)
        {
            var leave = await _repository.GetLeaveByIdAsync(id);

            if (leave == null)
                return "Leave Not Found";

            leave.Status = "Approved";

            await _repository.UpdateLeaveAsync(leave);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Approve",
                "Leave",
                $"Leave ID {id} approved.");

            return "Leave Approved Successfully";
        }

        public async Task<string> RejectLeaveAsync(int id)
        {
            var leave = await _repository.GetLeaveByIdAsync(id);

            if (leave == null)
                return "Leave Not Found";

            leave.Status = "Rejected";

            await _repository.UpdateLeaveAsync(leave);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Reject",
                "Leave",
                $"Leave ID {id} rejected.");

            return "Leave Rejected Successfully";
        }
    }
}
