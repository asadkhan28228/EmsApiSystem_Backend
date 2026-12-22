using EMSBLL.Interfaces;
using EMSDAL.Entities;
using EMSDAL.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace EMSBLL.Services
{
    public class EmployeeDocumentService : IEmployeeDocumentService
    {
        private readonly IEmployeeDocumentRepository _repository;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<EmployeeDocumentService> _logger;

        public EmployeeDocumentService(
            IEmployeeDocumentRepository repository,
            IWebHostEnvironment environment,
            ILogger<EmployeeDocumentService> logger)
        {
            _repository = repository;
            _environment = environment;
            _logger = logger;
        }

        // Upload Normal Document
        public async Task UploadDocumentAsync(
            int employeeId, IFormFile file)
        {
            await SaveFileAsync(employeeId, file, false);
        }

        // Upload Profile Picture
        public async Task<EmployeeDocumentDto> UploadProfilePictureAsync(
            int employeeId, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("No image selected.");
            }

            var extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            string[] allowedExtensions =
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            if (!allowedExtensions.Contains(extension))
            {
                throw new ArgumentException(
                    "Only JPG, JPEG, PNG and WEBP images are allowed.");
            }

            if (file.Length > 5 * 1024 * 1024)
            {
                throw new ArgumentException(
                    "Image size must not exceed 5 MB.");
            }

            if (!await IsValidImageAsync(file, extension))
            {
                throw new ArgumentException(
                    "Invalid image file.");
            }

            return await SaveFileAsync(employeeId, file, true);
        }

        // Save Actual File
        private async Task<EmployeeDocumentDto> SaveFileAsync(
            int employeeId,
            IFormFile file,
            bool isProfilePicture)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("No file selected.");
            }

            if (employeeId <= 0)
            {
                throw new ArgumentException("Invalid Employee ID.");
            }

            // Check Employee Existence
            if (!await _repository.EmployeeExistsAsync(employeeId))
            {
                throw new KeyNotFoundException(
                    "Employee not found.");
            }

            // Get Previous Profile Pictures
            var oldPictures = isProfilePicture
                ? await _repository.GetProfilePicturesAsync(employeeId)
                : new List<EmployeeDocument>();

            string folderName = isProfilePicture
                ? "ProfilePictures"
                : "Documents";

            string storageRoot = Path.Combine(
                _environment.ContentRootPath,
                "EmployeeUploads");

            string uploadFolder = Path.Combine(
                storageRoot, folderName);

            Directory.CreateDirectory(uploadFolder);

            string extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            string uniqueFileName =
                Guid.NewGuid().ToString() + extension;

            string fullPath = Path.Combine(
                uploadFolder, uniqueFileName);

            string contentType = isProfilePicture
                ? extension switch
                {
                    ".jpg" or ".jpeg" => "image/jpeg",
                    ".png" => "image/png",
                    ".webp" => "image/webp",
                    _ => "application/octet-stream"
                }
                : file.ContentType;

            var document = new EmployeeDocument
            {
                EmployeeId = employeeId,
                FileName = uniqueFileName,
                OriginalName = Path.GetFileName(file.FileName),
                FilePath = $"{folderName}/{uniqueFileName}",
                ContentType = contentType,
                FileSize = file.Length,
                UploadDate = DateTime.UtcNow,
                IsProfilePicture = isProfilePicture
            };

            try
            {
                // Save New File
                using (var stream = new FileStream(
                    fullPath, FileMode.CreateNew))
                {
                    await file.CopyToAsync(stream);
                }

                // Add New Document
                await _repository.AddAsync(document);

                // Remove Old Profile Picture Records
                foreach (var oldPicture in oldPictures)
                {
                    await _repository.DeleteAsync(oldPicture);
                }

                await _repository.SaveAsync();
            }
            catch
            {
                DeletePhysicalFile(document.FilePath);
                throw;
            }

            // Delete Old Physical Files After Database Save
            foreach (var oldPicture in oldPictures)
            {
                DeletePhysicalFile(oldPicture.FilePath);
            }

            _logger.LogInformation(
                "Document {DocumentId} uploaded for employee {EmployeeId}",
                document.Id,
                employeeId);

            return MapToDto(document);
        }

        // Get Employee Profile Picture
        public async Task<(Stream FileStream, string ContentType)>
            GetProfilePictureAsync(int employeeId)
        {
            if (!await _repository.EmployeeExistsAsync(employeeId))
                throw new KeyNotFoundException("Employee not found.");

            var pictures = await _repository.GetProfilePicturesAsync(employeeId);
            var picture = pictures.OrderByDescending(x => x.UploadDate)
                .FirstOrDefault();

            if (picture == null || string.IsNullOrWhiteSpace(picture.FilePath))
                throw new KeyNotFoundException("Profile picture not found.");

            string root = Path.GetFullPath(Path.Combine(
                _environment.ContentRootPath, "EmployeeUploads", "ProfilePictures"));
            string fullPath = Path.GetFullPath(Path.Combine(
                _environment.ContentRootPath, "EmployeeUploads", picture.FilePath));
            var comparison = OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

            if (!fullPath.StartsWith(root + Path.DirectorySeparatorChar, comparison))
                throw new KeyNotFoundException("Profile picture not found.");

            string contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => throw new KeyNotFoundException("Profile picture not found.")
            };

            try
            {
                var stream = new FileStream(fullPath, FileMode.Open,
                    FileAccess.Read, FileShare.Read | FileShare.Delete);
                return (stream, contentType);
            }
            catch (IOException ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
            {
                throw new KeyNotFoundException("Profile picture not found.", ex);
            }
        }

        // Get Employee Documents
        public async Task<List<EmployeeDocumentDto>>
            GetDocumentsByEmployeeIdAsync(int employeeId)
        {
            var documents =
                await _repository.GetByEmployeeIdAsync(employeeId);

            return documents.Select(MapToDto).ToList();
        }

        // Delete Document
        public async Task DeleteDocumentAsync(int id)
        {
            var document = await _repository.GetByIdAsync(id);

            if (document == null)
            {
                throw new KeyNotFoundException(
                    "Document not found.");
            }

            await _repository.DeleteAsync(document);
            await _repository.SaveAsync();

            DeletePhysicalFile(document.FilePath);

            _logger.LogInformation(
                "Document {DocumentId} deleted.", id);
        }

        // Delete Physical File
        private void DeletePhysicalFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return;
            }

            try
            {
                string storageRoot = Path.GetFullPath(
                    Path.Combine(
                        _environment.ContentRootPath,
                        "EmployeeUploads"));

                string fullPath = Path.GetFullPath(
                    Path.Combine(storageRoot, filePath));

                var comparison = OperatingSystem.IsWindows()
                    ? StringComparison.OrdinalIgnoreCase
                    : StringComparison.Ordinal;

                if (fullPath.StartsWith(
                    storageRoot + Path.DirectorySeparatorChar,
                    comparison)
                    && File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Unable to delete physical file {FilePath}",
                    filePath);
            }
        }

        // Validate Image File Signature
        private static async Task<bool> IsValidImageAsync(
            IFormFile file, string extension)
        {
            using var stream = file.OpenReadStream();

            byte[] header = new byte[12];

            int bytesRead = await stream.ReadAtLeastAsync(
                header, header.Length, false);

            return extension switch
            {
                ".jpg" or ".jpeg" =>
                    bytesRead >= 3 &&
                    header[0] == 0xFF &&
                    header[1] == 0xD8 &&
                    header[2] == 0xFF,

                ".png" =>
                    bytesRead >= 8 &&
                    header[0] == 0x89 &&
                    header[1] == 0x50 &&
                    header[2] == 0x4E &&
                    header[3] == 0x47 &&
                    header[4] == 0x0D &&
                    header[5] == 0x0A &&
                    header[6] == 0x1A &&
                    header[7] == 0x0A,

                ".webp" =>
                    bytesRead >= 12 &&
                    header[0] == 0x52 &&
                    header[1] == 0x49 &&
                    header[2] == 0x46 &&
                    header[3] == 0x46 &&
                    header[8] == 0x57 &&
                    header[9] == 0x45 &&
                    header[10] == 0x42 &&
                    header[11] == 0x50,

                _ => false
            };
        }

        // Entity to DTO Mapping
        private static EmployeeDocumentDto MapToDto(
            EmployeeDocument document)
        {
            return new EmployeeDocumentDto
            {
                Id = document.Id,
                EmployeeId = document.EmployeeId,
                FileName = document.FileName,
                OriginalName = document.OriginalName,
                FilePath = document.FilePath,
                ContentType = document.ContentType,
                FileSize = document.FileSize,
                UploadDate = document.UploadDate,
                IsProfilePicture = document.IsProfilePicture
            };
        }
    }
}
