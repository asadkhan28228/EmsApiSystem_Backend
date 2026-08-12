using System;
using System.Collections.Generic;
using System.Text;

using EmsApiSystem.DAL.Entities;

namespace EMSDAL.Interfaces
{
    public interface IDesignationRepository
    {
        Task AddDesignationAsync(Designation designation);

        Task<List<Designation>> GetAllDesignationsAsync();

        Task<Designation?> GetDesignationByIdAsync(int id);

        Task UpdateDesignationAsync(Designation designation);

        Task DeleteDesignationAsync(Designation designation);

        Task SaveChangesAsync();
    }
}