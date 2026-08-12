using EmsApiSystem.BLL.Dto.Department;
using EmsApiSystem.DAL.Entities;
using EMSBLL.Interfaces;
using EMSDAL.Interfaces;

namespace EMSBLL.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repository;

        public DepartmentService(IDepartmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<string> AddDepartmentAsync(AddDepartmentDto dto)
        {
            Department department = new Department
            {
                DepartmentName = dto.DepartmentName
            };

            await _repository.AddDepartmentAsync(department);

            await _repository.SaveChangesAsync();

            return "Department Added Successfully";
        }

        // Baaki methods baad me implement karenge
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
            {
                return null;
            }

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
            {
                return "Department Not Found";
            }

            department.DepartmentName = dto.DepartmentName;

            await _repository.UpdateDepartmentAsync(department);
            await _repository.SaveChangesAsync();

            return "Department Updated Successfully";
        }

        public async Task<string> DeleteDepartmentAsync(int id)
        {
            var department = await _repository.GetDepartmentByIdAsync(id);

            if (department == null)
            {

                return "Department Not Found";
            }

            await _repository.DeleteDepartmentAsync(department);
            await _repository.SaveChangesAsync();

            return "Department Deleted Successfully";
        }
    }
}