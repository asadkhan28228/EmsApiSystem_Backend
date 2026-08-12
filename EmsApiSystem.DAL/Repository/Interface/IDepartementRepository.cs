using System;
using System.Collections.Generic;
using System.Text;

using EmsApiSystem.DAL.Entities;

namespace EMSDAL.Interfaces
{
    public interface IDepartmentRepository
    {
        Task AddDepartmentAsync(Department department);

        Task<List<Department>> GetAllDepartmentsAsync();

        Task<Department?> GetDepartmentByIdAsync(int id);

        Task UpdateDepartmentAsync(Department department);

        Task DeleteDepartmentAsync(Department department);

        Task SaveChangesAsync();
    }
}