using System;
using System.Collections.Generic;
using System.Text;

using EmsApiSystem.DAL.Entities;

namespace EMSDAL.Interfaces
{
    public interface IPayrollRepository
    {
        Task AddPayrollAsync(Payroll payroll);

        Task<List<Payroll>> GetAllPayrollsAsync();

        Task<Payroll?> GetPayrollByIdAsync(int id);

        Task UpdatePayrollAsync(Payroll payroll);

        Task DeletePayrollAsync(Payroll payroll);

        Task<List<Payroll>> GetPayrollsByUserIdAsync(int userId);

        Task SaveChangesAsync();
    }
}