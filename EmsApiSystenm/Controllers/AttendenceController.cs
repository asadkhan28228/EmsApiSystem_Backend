using EmsApiSystem.BLL.Dto.Attendance;
using EMSBLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _service;

        public AttendanceController(IAttendanceService service)
        {
            _service = service;
        }

        // Check In
        [HttpPost("CheckIn")]
        public async Task<IActionResult> CheckIn(CheckInDto dto)
        {
            var result = await _service.CheckInAsync(dto);

            return Ok(result);
        }

        // Check Out
        [HttpPut("CheckOut/{employeeId}")]
        public async Task<IActionResult> CheckOut(int employeeId)
        {
            var result = await _service.CheckOutAsync(employeeId);

            return Ok(result);
        }

        // Get All Attendance
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAttendanceAsync();

            return Ok(result);
        }

        // Employee Attendance
        [HttpGet("Employee/{employeeId}")]
        public async Task<IActionResult> GetEmployeeAttendance(int employeeId)
        {
            var result = await _service.GetEmployeeAttendanceAsync(employeeId);

            return Ok(result);
        }

        // Today's Attendance
        [HttpGet("Today")]
        public async Task<IActionResult> TodayAttendance()
        {
            var result = await _service.GetTodayAttendanceAsync();

            return Ok(result);
        }
    }
}