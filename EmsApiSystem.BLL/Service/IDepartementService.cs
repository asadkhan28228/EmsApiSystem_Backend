using System;
using System.Collections.Generic;
using System.Text;
using EmsApiSystem.BLL.Dto.Department;

namespace EMSBLL.Interfaces
{
    public interface IDepartmentService
    {
        Task<string> AddDepartmentAsync(AddDepartmentDto dto);

        Task<List<DepartmentDto>> GetAllDepartmentsAsync();

        Task<DepartmentDto?> GetDepartmentByIdAsync(int id);

        Task<string> UpdateDepartmentAsync(UpdateDepartmentDto dto);

        Task<string> DeleteDepartmentAsync(int id);
    }
}
