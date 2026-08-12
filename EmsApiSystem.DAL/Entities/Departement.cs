using System;
using System.Collections.Generic;
using System.Text;

namespace EmsApiSystem.DAL.Entities
{
    public class Department
    {
        public int Id { get; set; }

        public string DepartmentName { get; set; } = string.Empty;
    }
}