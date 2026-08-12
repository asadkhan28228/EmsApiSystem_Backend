using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace EmsApiSystem.DAL.Entities
{
    public class Payroll
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public Employee? Employee { get; set; }

        public decimal BasicSalary { get; set; }

        public decimal Bonus { get; set; }

        public decimal Allowance { get; set; }

        public decimal Deduction { get; set; }

        public decimal Tax { get; set; }

        public decimal NetSalary { get; set; }

        public DateTime SalaryMonth { get; set; }
    }
}