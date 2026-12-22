using EMSDAL.Entities;
using EMSDAL.Interfaces;

namespace EmsApiSystem.DAL.Entities
{
    public class Employee : IAuditableEntity
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; } = string.Empty;

        public decimal Salary { get; set; }

        // Soft Delete
        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }

        // Audit Fields
        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }

        // Department and Designation
        public int DepartmentId { get; set; }

        public int DesignationId { get; set; }

        public Department? Department { get; set; }

        public Designation? Designation { get; set; }

        // User Relationship
        public int? UserId { get; set; }

        public User? User { get; set; }

        // Employee Documents
        public ICollection<EmployeeDocument> EmployeeDocuments { get; set; }
            = new List<EmployeeDocument>();
    }
}