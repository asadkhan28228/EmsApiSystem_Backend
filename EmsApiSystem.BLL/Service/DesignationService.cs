
using EmsApiSystem.BLL.Dto.Designation;
using EmsApiSystem.DAL.Entities;
using EMSBLL.Interfaces;
using EMSDAL.Interfaces;

namespace EMSBLL.Services
{
    public class DesignationService : IDesignationService
    {
        private readonly IDesignationRepository _repository;
        private readonly IAuditService _auditService;

        public DesignationService(
            IDesignationRepository repository,
            IAuditService auditService)
        {
            _repository = repository;
            _auditService = auditService;
        }

        public async Task<string> AddDesignationAsync(AddDesignationDto dto)
        {
            Designation designation = new Designation
            {
                DesignationName = dto.DesignationName,
                DepartmentId = dto.DepartmentId
            };

            await _repository.AddDesignationAsync(designation);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Create",
                "Designation",
                $"Designation '{designation.DesignationName}' created.");

            return "Designation Added Successfully";
        }

        public async Task<List<DesignationDto>> GetAllDesignationsAsync()
        {
            var designations = await _repository.GetAllDesignationsAsync();

            return designations.Select(x => new DesignationDto
            {
                Id = x.Id,
                DesignationName = x.DesignationName,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.Department!.DepartmentName
            }).ToList();
        }

        public async Task<DesignationDto?> GetDesignationByIdAsync(int id)
        {
            var designation = await _repository.GetDesignationByIdAsync(id);

            if (designation == null)
                return null;

            return new DesignationDto
            {
                Id = designation.Id,
                DesignationName = designation.DesignationName,
                DepartmentId = designation.DepartmentId,
                DepartmentName = designation.Department!.DepartmentName
            };
        }

        public async Task<string> UpdateDesignationAsync(UpdateDesignationDto dto)
        {
            var designation = await _repository.GetDesignationByIdAsync(dto.Id);

            if (designation == null)
                return "Designation Not Found";

            designation.DesignationName = dto.DesignationName;
            designation.DepartmentId = dto.DepartmentId;

            await _repository.UpdateDesignationAsync(designation);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Update",
                "Designation",
                $"Designation '{designation.DesignationName}' updated.");

            return "Designation Updated Successfully";
        }

        public async Task<string> DeleteDesignationAsync(int id)
        {
            var designation = await _repository.GetDesignationByIdAsync(id);

            if (designation == null)
                return "Designation Not Found";

            string designationName = designation.DesignationName;

            await _repository.DeleteDesignationAsync(designation);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Delete",
                "Designation",
                $"Designation '{designationName}' deleted.");

            return "Designation Deleted Successfully";
        }
    }
}
