
using EmsApiSystem.BLL.Model;
using EMSBLL.Interfaces;
using EMSDAL.Constants;
using EMSDAL.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EmsApiSystem.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin + "," + Roles.HR + "," + Roles.Employee)]
    public class EmployeeDocumentController : ControllerBase
    {
        private readonly IEmployeeDocumentService _service;
        private readonly AppDbContext _context;

        public EmployeeDocumentController(
            IEmployeeDocumentService service,
            AppDbContext context)
        {
            _service = service;
            _context = context;
        }

        // =========================================
        // Upload Document
        // Admin / HR: Any Employee
        // Employee: Own Documents Only
        // =========================================
        [HttpPost("Upload")]
        public async Task<IActionResult> Upload(
    [FromForm] int employeeId,
    [FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Please select a file."
                });
            }

            if (User.IsInRole(Roles.Employee))
            {
                var ownEmployeeId = await GetLoggedInEmployeeIdAsync();

                if (!ownEmployeeId.HasValue)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Employee profile not found."
                    });
                }

                employeeId = ownEmployeeId.Value;
            }
            else if (employeeId <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Employee ID is required."
                });
            }

            await _service.UploadDocumentAsync(employeeId, file);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Document uploaded successfully."
            });
        }

        // =========================================
        // Upload Profile Picture
        // Admin / HR: Any Employee
        // Employee: Own Profile Only
        // =========================================
        [HttpPost("UploadProfilePicture")]
        public async Task<IActionResult> UploadProfilePicture(
            [FromForm] int employeeId,
            [FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Please select a profile picture."
                });
            }

            if (User.IsInRole(Roles.Employee))
            {
                var ownEmployeeId = await GetLoggedInEmployeeIdAsync();

                if (!ownEmployeeId.HasValue)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Employee profile not found."
                    });
                }

                employeeId = ownEmployeeId.Value;
            }
            else if (employeeId <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Employee ID is required."
                });
            }

            var result = await _service.UploadProfilePictureAsync(employeeId, file);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Profile picture uploaded successfully.",
                Data = result
            });
        }

        [HttpGet("ProfilePicture/{employeeId}")]
        public async Task<IActionResult> GetProfilePicture(int employeeId)
        {
            if (employeeId <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid Employee ID."
                });
            }

            var canAccess = await CanAccessEmployeeAsync(employeeId);

            if (!canAccess)
            {
                return Forbid();
            }

            try
            {
                var result = await _service.GetProfilePictureAsync(employeeId);

                return File(result.FileStream, result.ContentType);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        // =========================================
        // Get Documents By Employee ID
        // Admin / HR: Any Employee
        // Employee: Own Documents Only
        // =========================================
        [HttpGet("Employee/{employeeId}")]
        public async Task<IActionResult> GetDocumentsByEmployee(int employeeId)
        {
            if (employeeId <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid Employee ID."
                });
            }

            var canAccess = await CanAccessEmployeeAsync(employeeId);

            if (!canAccess)
            {
                return Forbid();
            }

            var result = await _service.GetDocumentsByEmployeeIdAsync(employeeId);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Employee documents retrieved successfully.",
                Data = result
            });
        }

        // =========================================
        // Get My Documents
        // Employee Only
        // =========================================
        [HttpGet("MyDocuments")]
        [Authorize(Roles = Roles.Employee)]
        public async Task<IActionResult> GetMyDocuments()
        {
            var employeeId = await GetLoggedInEmployeeIdAsync();

            if (!employeeId.HasValue)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Employee profile not found."
                });
            }

            var result = await _service.GetDocumentsByEmployeeIdAsync(
                employeeId.Value
            );

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Your documents retrieved successfully.",
                Data = result
            });
        }

        // =========================================
        // Delete Document
        // Admin / HR Only
        // =========================================
        [HttpDelete("{id}")]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid document ID."
                });
            }

            await _service.DeleteDocumentAsync(id);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Document deleted successfully."
            });
        }

        // =========================================
        // Get Logged-in Employee ID From JWT
        // =========================================
        private async Task<int?> GetLoggedInEmployeeIdAsync()
        {
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return null;
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.UserId == userId);

            return employee?.Id;
        }

        // =========================================
        // Check Employee Access
        // Admin / HR: Any Employee
        // Employee: Own Employee Only
        // =========================================
        private async Task<bool> CanAccessEmployeeAsync(int employeeId)
        {
            if (User.IsInRole(Roles.Admin) ||
                User.IsInRole(Roles.HR))
            {
                return await _context.Employees
                    .AnyAsync(e => e.Id == employeeId);
            }

            if (User.IsInRole(Roles.Employee))
            {
                var ownEmployeeId = await GetLoggedInEmployeeIdAsync();

                return ownEmployeeId.HasValue &&
                       ownEmployeeId.Value == employeeId;
            }

            return false;
        }
    }
}
