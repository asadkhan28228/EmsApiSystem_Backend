using EMSBLL.Interfaces;
using EMSDAL.Entities;
using EMSDAL.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace EMSBLL.Services
{
    public class EmployeeDocumentService : IEmployeeDocumentService
    {
        private readonly IEmployeeDocumentRepository _repository;


        public EmployeeDocumentService(IEmployeeDocumentRepository repository)
        {
            _repository = repository;
        }

        public async Task UploadDocumentAsync(int employeeId, IFormFile file)
        {
            Console.WriteLine($"EmployeeId Received = {employeeId}");

            if (file == null || file.Length == 0)
            {
                throw new Exception("No file selected.");
            }
                

            EmployeeDocument document = new EmployeeDocument
            {
                EmployeeId = employeeId,
                FileName = file.FileName,
                OriginalName = file.FileName,
                FilePath = "",
                ContentType = file.ContentType,
                FileSize = file.Length,
                UploadDate = DateTime.Now
            };

            Console.WriteLine($"Saving EmployeeId = {document.EmployeeId}");

            await _repository.AddAsync(document);
            await _repository.SaveAsync();
        }

        public async Task<List<EmployeeDocumentDto>> GetDocumentsByEmployeeIdAsync(int employeeId)
        {
            var documents = await _repository.GetByEmployeeIdAsync(employeeId);

            return documents.Select(x => new EmployeeDocumentDto
            {
                Id = x.Id,
                EmployeeId = x.EmployeeId,
                FileName = x.FileName,
                OriginalName = x.OriginalName,
                FilePath = x.FilePath,
                ContentType = x.ContentType,
                FileSize = x.FileSize,
                UploadDate = x.UploadDate
            }).ToList();
        }

        public async Task DeleteDocumentAsync(int id)
        {
            var document = await _repository.GetByIdAsync(id);

            if (document == null)
            {
                throw new Exception("Document not found.");
            }
                
            await _repository.DeleteAsync(document);
            await _repository.SaveAsync();
        }

    }
}