using System;
using System.Collections.Generic;
using System.Text;

using EmsApiSystem.BLL.Dto.Payroll;

namespace EMSBLL.Interfaces
{
    public interface IPayrollService
    {
        Task<string> AddPayrollAsync(AddPayrollDto dto);

        Task<List<PayrollDto>> GetAllPayrollsAsync();

        Task<PayrollDto?> GetPayrollByIdAsync(int id);

        Task<string> UpdatePayrollAsync(UpdatePayrollDto dto);

        Task<string> DeletePayrollAsync(int id);

        Task<List<PayrollDto>> GetMyPayrollsAsync(int userId);
    }
}