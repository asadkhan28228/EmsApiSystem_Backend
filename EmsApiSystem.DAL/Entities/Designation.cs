using System;
using EMSDAL.Interfaces;

namespace EmsApiSystem.DAL.Entities
{
    public class Designation : IAuditableEntity
    {
        public int Id { get; set; }

        public string DesignationName { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        public Department? Department { get; set; }

        // Audit Fields
        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}