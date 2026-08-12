using EMSBLL.Dto;
using EMSBLL.Interfaces;
using EMSDAL.Entities;
using EMSDAL.Interfaces;

namespace EMSBLL.Services
{
    public class AuditService : IAuditService
    {
        private readonly IAuditRepository _repository;

        public AuditService(IAuditRepository repository)
        {
            _repository = repository;
        }

        public async Task AddAuditAsync(
            string userName,
            string action,
            string module,
            string description,
            string ipAddress)
        {
            AuditLog audit = new AuditLog
            {
                UserName = userName,
                Action = action,
                Module = module,
                Description = description,
                ActionDate = DateTime.Now,
                IpAddress = ipAddress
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