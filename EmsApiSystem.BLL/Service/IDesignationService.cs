using System;
using System.Collections.Generic;
using System.Text;

using EmsApiSystem.BLL.Dto.Designation;

namespace EMSBLL.Interfaces
{
    public interface IDesignationService
    {
        Task<string> AddDesignationAsync(AddDesignationDto dto);

        Task<List<DesignationDto>> GetAllDesignationsAsync();

        Task<DesignationDto?> GetDesignationByIdAsync(int id);

        Task<string> UpdateDesignationAsync(UpdateDesignationDto dto);

        Task<string> DeleteDesignationAsync(int id);
    }
}