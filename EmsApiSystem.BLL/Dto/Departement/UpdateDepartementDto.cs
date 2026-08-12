using System;
using System.Collections.Generic;
using System.Text;

namespace EmsApiSystem.BLL.Dto.Department
{
    public class UpdateDepartmentDto
    {
        public int Id { get; set; }

        public string DepartmentName { get; set; } = string.Empty;
    }
}