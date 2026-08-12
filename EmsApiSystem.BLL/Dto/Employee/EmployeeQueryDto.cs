using System;
using System.Collections.Generic;
using System.Text;

namespace EmsApiSystem.BLL.Dto.Employee
{
    public class EmployeeQueryDto
    {
        public string? Search { get; set; }

        public int? DepartmentId { get; set; }

        public int? DesignationId { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public string SortBy { get; set; } = "Id";

        public string SortOrder { get; set; } = "asc";
    }
}