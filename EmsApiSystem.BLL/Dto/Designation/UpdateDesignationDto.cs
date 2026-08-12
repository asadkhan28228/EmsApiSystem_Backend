using System;
using System.Collections.Generic;
using System.Text;

namespace EmsApiSystem.BLL.Dto.Designation
{
    public class UpdateDesignationDto
    {
        public int Id { get; set; }

        public string DesignationName { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
    }
}