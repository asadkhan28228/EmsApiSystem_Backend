using System;
using EMSDAL.Interfaces;

namespace EmsApiSystem.DAL.Entities
{
    public class Department : IAuditableEntity
    {
        public int Id { get; set; }

        public string DepartmentName { get; set; } = string.Empty;

        // Audit Fields
        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}