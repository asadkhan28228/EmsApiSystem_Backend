using System;
using System.Collections.Generic;
using System.Text;

namespace EmsApiSystem.DAL.Entities
{
    public class Designation
    {
        public int Id { get; set; }

        public string DesignationName { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        public Department? Department { get; set; }
    }
}