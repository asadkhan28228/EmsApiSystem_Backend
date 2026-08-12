namespace EmsApiSystem.BLL.Dto.Dashboard
{
    public class RecentEmployeeDto
    {
        public string FullName { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string Designation { get; set; } = string.Empty;

        public DateTime HireDate { get; set; }
    }
}