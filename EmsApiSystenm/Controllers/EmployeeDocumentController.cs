using EMSBLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmsApiSystem.PL.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeDocumentController : ControllerBase
    {
        private readonly IEmployeeDocumentService _service;

        public EmployeeDocumentController(IEmployeeDocumentService service)
        {
            _service = service;
        }

        //=========================================
        // Upload Document
        //=========================================
        [HttpPost("Upload")]
        public async Task<IActionResult> Upload(int employeeId, IFormFile file)
        {
            await _service.UploadDocumentAsync(employeeId, file);

            return Ok(new
            {
                Message = "Document uploaded successfully."
            });
        }

        //=========================================
        // Get Documents By Employee
        //=========================================
        [HttpGet("Employee/{employeeId}")]
        public async Task<IActionResult> GetDocumentsByEmployee(int employeeId)
        {
            var result = await _service.GetDocumentsByEmployeeIdAsync(employeeId);

            return Ok(result);
        }

        //=========================================
        // Delete Document
        //=========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteDocumentAsync(id);

            return Ok(new
            {
                Message = "Document deleted successfully."
            });
        }
    }
}