using EMSDAL.Entities;

namespace EmsApiSystem.DAL.Entities
{
    public class Employee
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public string Gender { get; set; } = string.Empty;

        public decimal Salary { get; set; }

        public int DepartmentId { get; set; }

        public int DesignationId { get; set; }

        public Department? Department { get; set; }

        public Designation? Designation { get; set; }

        public User? User { get; set; }

        public ICollection<EmployeeDocument> EmployeeDocuments { get; set; }
            = new List<EmployeeDocument>();
    }
}