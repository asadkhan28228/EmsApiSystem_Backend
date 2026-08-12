using System;
using System.Collections.Generic;
using System.Text;

namespace EmsApiSystem.BLL.Dto.Designation
{
    public class AddDesignationDto
    {
        public string DesignationName { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
    }
}