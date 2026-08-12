using System;
using System.Collections.Generic;
using System.Text;

namespace EmsApiSystem.BLL.Dto.Leave
{
    public class AddLeaveDto
    {
        public int EmployeeId { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public string Reason { get; set; } = string.Empty;
    }
}