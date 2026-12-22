
using EMSBLL.Dto;
using EMSBLL.Interfaces;
using EMSDAL.Entities;
using EMSDAL.Interfaces;

namespace EMSBLL.Services
{
    public class AuditService : IAuditService
    {
        private readonly IAuditRepository _repository;
        private readonly ICurrentUserService _currentUser;

        public AuditService(
            IAuditRepository repository,
            ICurrentUserService currentUser)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public async Task AddAuditAsync(
            string action,
            string module,
            string description)
        {
            AuditLog audit = new AuditLog
            {
                UserName = _currentUser.UserName,
                Action = action,
                Module = module,
                Description = description,
                ActionDate = DateTime.UtcNow,
                IpAddress = _currentUser.IpAddress
            };

            await _repository.AddAsync(audit);
            await _repository.SaveAsync();
        }

        public async Task<List<AuditLogDto>> GetAllAsync()
        {
            var data = await _repository.GetAllAsync();

            return data.Select(x => new AuditLogDto
            {
                Id = x.Id,
                UserName = x.UserName,
                Action = x.Action,
                Module = x.Module,
                Description = x.Description,
                ActionDate = x.ActionDate,
                IpAddress = x.IpAddress
            }).ToList();
        }
    }
}
