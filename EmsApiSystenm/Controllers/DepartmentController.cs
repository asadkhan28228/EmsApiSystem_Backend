using EmsApiSystem.BLL.Dto.Department;
using EMSBLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _service;

        public DepartmentController(IDepartmentService service)
        {
            _service = service;
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> AddDepartment(AddDepartmentDto dto)
        {
            var result = await _service.AddDepartmentAsync(dto);

            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> GetAllDepartments()
        {
            var result = await _service.GetAllDepartmentsAsync();

            return Ok(result);
        }
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            var result = await _service.GetDepartmentByIdAsync(id);

            if (result == null)
                return NotFound("Department Not Found");

            return Ok(result);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateDepartment(UpdateDepartmentDto dto)
        {
            var result = await _service.UpdateDepartmentAsync(dto);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var result = await _service.DeleteDepartmentAsync(id);

            return Ok(result);
        }
    }
}