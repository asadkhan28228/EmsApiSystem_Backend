using EmsApiSystem.BLL.Dto.Payroll;
using EMSBLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PayrollController : ControllerBase
    {
        private readonly IPayrollService _service;

        public PayrollController(
            IPayrollService service)
        {
            _service = service;
        }

        //=================================
        // Add Payroll
        // Admin + Employee
        //=================================
        [HttpPost]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> AddPayroll(
            AddPayrollDto dto)
        {
            var result =
                await _service.AddPayrollAsync(dto);

            return Ok(result);
        }

        //=================================
        // Get All Payrolls
        // Admin + Employee
        //=================================
        [HttpGet]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> GetAllPayrolls()
        {
            var result =
                await _service.GetAllPayrollsAsync();

            return Ok(result);
        }

        //=================================
        // Get Payroll By Id
        // Admin Only
        //=================================
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPayrollById(
            int id)
        {
            var result =
                await _service.GetPayrollByIdAsync(id);

            if (result == null)
            {
                return NotFound(
                    "Payroll Not Found");
            }

            return Ok(result);
        }

        //=================================
        // Update Payroll
        // Admin Only
        //=================================
        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdatePayroll(
            UpdatePayrollDto dto)
        {
            var result =
                await _service.UpdatePayrollAsync(dto);

            return Ok(result);
        }

        //=================================
        // Delete Payroll
        // Admin Only
        //=================================
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeletePayroll(
            int id)
        {
            var result =
                await _service.DeletePayrollAsync(id);

            return Ok(result);
        }
    }
}