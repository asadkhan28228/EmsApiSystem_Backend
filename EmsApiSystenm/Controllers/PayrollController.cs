
using EmsApiSystem.BLL.Dto.Payroll;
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
    public class PayrollController : ControllerBase
    {
        private readonly IPayrollService _service;

        public PayrollController(IPayrollService service)
        {
            _service = service;
        }

        // Add Payroll - Admin and HR
        [HttpPost]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> AddPayroll(AddPayrollDto dto)
        {
            var result = await _service.AddPayrollAsync(dto);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Add payroll request processed.",
                Data = result
            });
        }

        // Get All Payrolls - All roles
        [HttpGet]
        public async Task<IActionResult> GetAllPayrolls()
        {
            var result = await _service.GetAllPayrollsAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Payroll records retrieved successfully.",
                Data = result
            });
        }

        // Get Payroll By ID - All roles
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPayrollById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Payroll ID is required.",
                    Data = null
                });
            }

            var result = await _service.GetPayrollByIdAsync(id);

            if (result == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Payroll Not Found",
                    Data = null
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Payroll retrieved successfully.",
                Data = result
            });
        }

        // Update Payroll - Admin and HR
        [HttpPut]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> UpdatePayroll(UpdatePayrollDto dto)
        {
            var result = await _service.UpdatePayrollAsync(dto);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Update payroll request processed.",
                Data = result
            });
        }

        // Delete Payroll - Admin and HR
        [HttpDelete("{id}")]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> DeletePayroll(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Payroll ID is required.",
                    Data = null
                });
            }

            var result = await _service.DeletePayrollAsync(id);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Delete payroll request processed.",
                Data = result
            });
        }
    }
}
