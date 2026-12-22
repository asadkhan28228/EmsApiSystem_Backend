
using EmsApiSystem.BLL.Dto.Department;
using EmsApiSystem.DAL.Entities;
using EMSBLL.Interfaces;
using EMSDAL.Interfaces;

namespace EMSBLL.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repository;
        private readonly IAuditService _auditService;

        public DepartmentService(
            IDepartmentRepository repository,
            IAuditService auditService)
        {
            _repository = repository;
            _auditService = auditService;
        }

        public async Task<string> AddDepartmentAsync(AddDepartmentDto dto)
        {
            Department department = new Department
            {
                DepartmentName = dto.DepartmentName
            };

            await _repository.AddDepartmentAsync(department);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Create",
                "Department",
                $"Department '{department.DepartmentName}' created.");

            return "Department Added Successfully";
        }

        public async Task<List<DepartmentDto>> GetAllDepartmentsAsync()
        {
            var departments = await _repository.GetAllDepartmentsAsync();

            return departments.Select(x => new DepartmentDto
            {
                Id = x.Id,
                DepartmentName = x.DepartmentName
            }).ToList();
        }

        public async Task<DepartmentDto?> GetDepartmentByIdAsync(int id)
        {
            var department = await _repository.GetDepartmentByIdAsync(id);

            if (department == null)
                return null;

            return new DepartmentDto
            {
                Id = department.Id,
                DepartmentName = department.DepartmentName
            };
        }

        public async Task<string> UpdateDepartmentAsync(UpdateDepartmentDto dto)
        {
            var department = await _repository.GetDepartmentByIdAsync(dto.Id);

            if (department == null)
                return "Department Not Found";

            department.DepartmentName = dto.DepartmentName;

            await _repository.UpdateDepartmentAsync(department);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Update",
                "Department",
                $"Department '{department.DepartmentName}' updated.");

            return "Department Updated Successfully";
        }

        public async Task<string> DeleteDepartmentAsync(int id)
        {
            var department = await _repository.GetDepartmentByIdAsync(id);

            if (department == null)
                return "Department Not Found";

            string departmentName = department.DepartmentName;

            await _repository.DeleteDepartmentAsync(department);
            await _repository.SaveChangesAsync();

            await _auditService.AddAuditAsync(
                "Delete",
                "Department",
                $"Department '{departmentName}' deleted.");

            return "Department Deleted Successfully";
        }
    }
}
