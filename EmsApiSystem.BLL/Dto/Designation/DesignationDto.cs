using System;
using System.Collections.Generic;
using System.Text;
namespace EmsApiSystem.BLL.Dto.Designation
{
    public class DesignationDto
    {
        public int Id { get; set; }

        public string DesignationName { get; set; }

        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;
    }
}