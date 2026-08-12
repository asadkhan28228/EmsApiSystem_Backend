using Microsoft.AspNetCore.Http;

public class UploadDocumentDto
{
    public int EmployeeId { get; set; }

    public IFormFile File { get; set; } = null!;
}