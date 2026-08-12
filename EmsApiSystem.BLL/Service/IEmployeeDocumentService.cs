
using Microsoft.AspNetCore.Http;

namespace EMSBLL.Interfaces
{
    public interface IEmployeeDocumentService
    {
        Task UploadDocumentAsync(int employeeId, IFormFile file);

        Task<List<EmployeeDocumentDto>> GetDocumentsByEmployeeIdAsync(int employeeId);

        Task DeleteDocumentAsync(int id);
    }
}