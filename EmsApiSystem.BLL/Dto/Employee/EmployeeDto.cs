namespace EmsApiSystem.BLL.Dto.Employee
{
    public class EmployeeDto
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

        // Add these
        public string DepartmentName { get; set; } = string.Empty;

        public string DesignationName { get; set; } = string.Empty;
    }
}