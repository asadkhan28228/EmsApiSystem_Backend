using System;
using System.Collections.Generic;
using System.Text;

namespace EmsApiSystem.BLL.Dto.Payroll
{
    public class AddPayrollDto
    {
        public int EmployeeId { get; set; }

        public decimal BasicSalary { get; set; }

        public decimal Bonus { get; set; }

        public decimal Allowance { get; set; }

        public decimal Deduction { get; set; }

        public decimal Tax { get; set; }

        public DateTime SalaryMonth { get; set; }
    }
}