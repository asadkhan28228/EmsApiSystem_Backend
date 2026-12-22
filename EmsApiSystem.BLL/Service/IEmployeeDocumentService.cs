using Microsoft.AspNetCore.Http;

namespace EMSBLL.Interfaces
{
    public interface IEmployeeDocumentService
    {
        Task UploadDocumentAsync(int employeeId, IFormFile file);

        Task<List<EmployeeDocumentDto>> GetDocumentsByEmployeeIdAsync(
            int employeeId);

        Task DeleteDocumentAsync(int id);

        // Upload Employee Profile Picture
        Task<EmployeeDocumentDto> UploadProfilePictureAsync(
            int employeeId, IFormFile file);

        // Get Employee Profile Picture
        Task<(Stream FileStream, string ContentType)>
            GetProfilePictureAsync(int employeeId);
    }
}