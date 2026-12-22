
using EmsApiSystem.BLL.Dto.Attendance;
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
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _service;
        private readonly AppDbContext _context;

        public AttendanceController(
            IAttendanceService service,
            AppDbContext context)
        {
            _service = service;
            _context = context;
        }

        // Check In
        // Employee: own attendance only
        // Admin/HR: any employee
        [HttpPost("CheckIn")]
        public async Task<IActionResult> CheckIn(CheckInDto dto)
        {
            if (User.IsInRole(Roles.Employee))
            {
                var ownEmployeeId = await GetLoggedInEmployeeIdAsync();

                if (!ownEmployeeId.HasValue)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Employee profile not found.",
                        Data = null
                    });
                }

                dto.EmployeeId = ownEmployeeId.Value;
            }
            else if (dto.EmployeeId <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Employee ID is required.",
                    Data = null
                });
            }

            var result = await _service.CheckInAsync(dto);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Check-in request processed.",
                Data = result
            });
        }

        // Check Out
        // Employee: own attendance only
        // Admin/HR: any employee
        [HttpPut("CheckOut/{employeeId}")]
        public async Task<IActionResult> CheckOut(int employeeId)
        {
            if (User.IsInRole(Roles.Employee))
            {
                var ownEmployeeId = await GetLoggedInEmployeeIdAsync();

                if (!ownEmployeeId.HasValue)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Employee profile not found.",
                        Data = null
                    });
                }

                employeeId = ownEmployeeId.Value;
            }
            else if (employeeId <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Employee ID is required.",
                    Data = null
                });
            }

            var result = await _service.CheckOutAsync(employeeId);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Check-out request processed.",
                Data = result
            });
        }

        // Get All Attendance - All roles (read only)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAttendanceAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Attendance records retrieved successfully.",
                Data = result
            });
        }

        // Get Attendance By Employee ID - All roles (read only)
        [HttpGet("Employee/{employeeId}")]
        public async Task<IActionResult> GetEmployeeAttendance(int employeeId)
        {
            if (employeeId <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Employee ID is required."
                });
            }

            var result = await _service.GetEmployeeAttendanceAsync(employeeId);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Attendance history retrieved successfully.",
                Data = result
            });
        }

        // Today's Attendance - All roles (read only)
        [HttpGet("Today")]
        public async Task<IActionResult> TodayAttendance()
        {
            var result = await _service.GetTodayAttendanceAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Today's attendance retrieved successfully.",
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
