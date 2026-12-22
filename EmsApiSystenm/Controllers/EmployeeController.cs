
using EmsApiSystem.BLL.Dto.Employee;
using EmsApiSystem.BLL.Model;
using EMSBLL.Interfaces;
using EMSDAL.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin + "," + Roles.HR + "," + Roles.Employee)]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        // Add Employee - Admin and HR only
        [HttpPost]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> AddEmployee(AddEmployeeDto dto)
        {
            var result = await _service.AddEmployeeAsync(dto);

            if (result != "Employee Added Successfully")
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = result
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = result
            });
        }

        // Get All Employees - All roles
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var result = await _service.GetAllEmployeesAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Employees retrieved successfully.",
                Data = result
            });
        }

        // Get Employee By ID - All roles
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Employee ID is required."
                });
            }

            var result = await _service.GetEmployeeByIdAsync(id);

            if (result == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Employee Not Found"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Employee retrieved successfully.",
                Data = result
            });
        }

        // Update Employee - Admin and HR only
        [HttpPut]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> UpdateEmployee(UpdateEmployeeDto dto)
        {
            var result = await _service.UpdateEmployeeAsync(dto);

            if (result == "Employee Not Found")
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = result
                });
            }

            if (result != "Employee Updated Successfully")
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = result
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = result
            });
        }

        // Delete Employee - Admin and HR only
        [HttpDelete("{id}")]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Employee ID is required."
                });
            }

            var result = await _service.DeleteEmployeeAsync(id);

            if (result == "Employee Not Found")
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = result
                });
            }

            if (result != "Employee Deleted Successfully")
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = result
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = result
            });
        }

        // Search Employees - All roles (read only)
        [HttpGet("search")]
        public async Task<IActionResult> SearchEmployees(
            [FromQuery] EmployeeQueryDto dto)
        {
            var result = await _service.SearchEmployeesAsync(dto);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Employee search completed successfully.",
                Data = result
            });
        }

        // Employee Count - All roles (read only)
        [HttpGet("count")]
        public async Task<IActionResult> Count(
            string? search,
            int? departmentId,
            int? designationId)
        {
            var total = await _service.GetEmployeeCountAsync(
                search,
                departmentId,
                designationId);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Employee count retrieved successfully.",
                Data = total
            });
        }
    }
}
