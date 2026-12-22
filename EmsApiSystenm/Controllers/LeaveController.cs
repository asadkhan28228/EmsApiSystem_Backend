
using EmsApiSystem.BLL.Dto.Leave;
using EmsApiSystem.BLL.Model;
using EMSBLL.Interfaces;
using EMSDAL.Constants;
using EMSDAL.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin + "," + Roles.HR + "," + Roles.Employee)]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _service;
        private readonly AppDbContext _context;

        public LeaveController(
            ILeaveService service,
            AppDbContext context)
        {
            _service = service;
            _context = context;
        }

        // Apply Leave - All roles
        // Employee can apply only for himself
        [HttpPost]
        public async Task<IActionResult> ApplyLeave(AddLeaveDto dto)
        {
            if (User.IsInRole(Roles.Employee))
            {
                var employeeId = await GetLoggedInEmployeeIdAsync();

                if (!employeeId.HasValue)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Employee profile not found.",
                        Data = null
                    });
                }

                dto.EmployeeId = employeeId.Value;
            }

            var result = await _service.ApplyLeaveAsync(dto);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Leave application request processed.",
                Data = result
            });
        }

        // Get All Leaves - All roles (read only)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllLeavesAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Leave records retrieved successfully.",
                Data = result
            });
        }

        // Get Leave By ID - All roles (read only)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Leave ID is required."
                });
            }

            var result = await _service.GetLeaveByIdAsync(id);

            if (result == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Leave Not Found"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Leave retrieved successfully.",
                Data = result
            });
        }

        // Own Leave History - Employee
        [HttpGet("MyLeaves")]
        [Authorize(Roles = Roles.Employee)]
        public async Task<IActionResult> GetMyLeaves()
        {
            var employeeId = await GetLoggedInEmployeeIdAsync();

            if (!employeeId.HasValue)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Employee profile not found.",
                    Data = null
                });
            }

            var leaves = await _context.Leaves
                .AsNoTracking()
                .Where(x => x.EmployeeId == employeeId.Value)
                .OrderByDescending(x => x.FromDate)
                .Select(x => new
                {
                    x.Id,
                    x.EmployeeId,
                    x.FromDate,
                    x.ToDate,
                    x.Reason,
                    x.Status
                })
                .ToListAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Your leave history retrieved successfully.",
                Data = leaves
            });
        }

        // Update Leave - Admin and HR
        [HttpPut]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> Update(UpdateLeaveDto dto)
        {
            var result = await _service.UpdateLeaveAsync(dto);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Update leave request processed.",
                Data = result
            });
        }

        // Delete Leave - Admin and HR
        [HttpDelete("{id}")]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Leave ID is required.",
                    Data = null
                });
            }

            var result = await _service.DeleteLeaveAsync(id);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Delete leave request processed.",
                Data = result
            });
        }

        // Approve Leave - Admin and HR
        [HttpPut("Approve/{id}")]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> Approve(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Leave ID is required.",
                    Data = null
                });
            }

            var result = await _service.ApproveLeaveAsync(id);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Leave approval request processed.",
                Data = result
            });
        }

        // Reject Leave - Admin and HR
        [HttpPut("Reject/{id}")]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> Reject(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Leave ID is required.",
                    Data = null
                });
            }

            var result = await _service.RejectLeaveAsync(id);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Leave rejection request processed.",
                Data = result
            });
        }

        // Get Logged-in Employee ID
        private async Task<int?> GetLoggedInEmployeeIdAsync()
        {
            var userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            if (!int.TryParse(userId, out int loggedInUserId)
                || loggedInUserId <= 0)
            {
                return null;
            }

            return await _context.Employees
                .AsNoTracking()
                .Where(e => e.UserId == loggedInUserId)
                .Select(e => (int?)e.Id)
                .FirstOrDefaultAsync();
        }
    }
}
