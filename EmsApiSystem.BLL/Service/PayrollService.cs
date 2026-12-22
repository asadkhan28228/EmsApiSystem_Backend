using System;
using System.Collections.Generic;
using System.Text;
using EmsApiSystem.BLL.Dto.Payroll;
using EmsApiSystem.DAL.Entities;
using EMSBLL.Interfaces;
using EMSDAL.Interfaces;

namespace EMSBLL.Services
{
    public class PayrollService : IPayrollService
    {
        private readonly IPayrollRepository _repository;

        public PayrollService(IPayrollRepository repository)
        {
            _repository = repository;
        }

        // Add Payroll
        public async Task<string> AddPayrollAsync(AddPayrollDto dto)
        {
            Payroll payroll = new Payroll
            {
                EmployeeId = dto.EmployeeId,
                BasicSalary = dto.BasicSalary,
                Bonus = dto.Bonus,
                Allowance = dto.Allowance,
                Deduction = dto.Deduction,
                Tax = dto.Tax,
                SalaryMonth = dto.SalaryMonth,

                // Net Salary Formula
                NetSalary = dto.BasicSalary + dto.Bonus + dto.Allowance - dto.Deduction - dto.Tax
            };

            await _repository.AddPayrollAsync(payroll);
            await _repository.SaveChangesAsync();

            return "Payroll Added Successfully";
        }

        // Get All Payrolls
        public async Task<List<PayrollDto>> GetAllPayrollsAsync()
        {
            var payrolls = await _repository.GetAllPayrollsAsync();

            return payrolls.Select(x => new PayrollDto
            {
                Id = x.Id,
                EmployeeName = x.Employee!.FirstName + " " + x.Employee.LastName,
                BasicSalary = x.BasicSalary,
                Bonus = x.Bonus,
                Allowance = x.Allowance,
                Deduction = x.Deduction,
                Tax = x.Tax,
                NetSalary = x.NetSalary,
                SalaryMonth = x.SalaryMonth
            }).ToList();
        }

        // Get Payroll By Id
        public async Task<PayrollDto?> GetPayrollByIdAsync(int id)
        {
            var payroll = await _repository.GetPayrollByIdAsync(id);

            if (payroll == null)
                return null;

            return new PayrollDto
            {
                Id = payroll.Id,
                EmployeeName = payroll.Employee!.FirstName + " " + payroll.Employee.LastName,
                BasicSalary = payroll.BasicSalary,
                Bonus = payroll.Bonus,
                Allowance = payroll.Allowance,
                Deduction = payroll.Deduction,
                Tax = payroll.Tax,
                NetSalary = payroll.NetSalary,
                SalaryMonth = payroll.SalaryMonth
            };
        }

        // Update Payroll
        public async Task<string> UpdatePayrollAsync(UpdatePayrollDto dto)
        {
            var payroll = await _repository.GetPayrollByIdAsync(dto.Id);

            if (payroll == null)
                return "Payroll Not Found";

            payroll.BasicSalary = dto.BasicSalary;
            payroll.Bonus = dto.Bonus;
            payroll.Allowance = dto.Allowance;
            payroll.Deduction = dto.Deduction;
            payroll.Tax = dto.Tax;
            payroll.SalaryMonth = dto.SalaryMonth;

            payroll.NetSalary =
                dto.BasicSalary +
                dto.Bonus +
                dto.Allowance -
                dto.Deduction -
                dto.Tax;

            await _repository.UpdatePayrollAsync(payroll);
            await _repository.SaveChangesAsync();

            return "Payroll Updated Successfully";
        }

        // Delete Payroll
        public async Task<string> DeletePayrollAsync(int id)
        {
            var payroll = await _repository.GetPayrollByIdAsync(id);

            if (payroll == null)
                return "Payroll Not Found";

            await _repository.DeletePayrollAsync(payroll);
            await _repository.SaveChangesAsync();

            return "Payroll Deleted Successfully";
        }

        // Get Logged-in Employee's Own Payrolls
        public async Task<List<PayrollDto>> GetMyPayrollsAsync(int userId)
        {
            var payrolls = await _repository.GetPayrollsByUserIdAsync(userId);

            return payrolls.Select(x => new PayrollDto
            {
                Id = x.Id,
                EmployeeName = x.Employee!.FirstName + " " + x.Employee.LastName,
                BasicSalary = x.BasicSalary,
                Bonus = x.Bonus,
                Allowance = x.Allowance,
                Deduction = x.Deduction,
                Tax = x.Tax,
                NetSalary = x.NetSalary,
                SalaryMonth = x.SalaryMonth
            }).ToList();
        }
    }
}