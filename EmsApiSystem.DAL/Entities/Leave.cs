using System;
using System.Collections.Generic;
using System.Text;

namespace EmsApiSystem.DAL.Entities
{
    public class Leave
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public Employee? Employee { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";
    }
}