
using EmsApiSystem.BLL.Dto.Department;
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
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _service;

        public DepartmentController(IDepartmentService service)
        {
            _service = service;
        }

        // Add Department - Admin and HR
        [HttpPost]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> AddDepartment(AddDepartmentDto dto)
        {
            var result = await _service.AddDepartmentAsync(dto);

            if (result != "Department Added Successfully")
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

        // Get All Departments - All roles
        [HttpGet]
        public async Task<IActionResult> GetAllDepartments()
        {
            var result = await _service.GetAllDepartmentsAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Departments retrieved successfully.",
                Data = result
            });
        }

        // Get Department By ID - All roles
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDepartmentById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Department ID is required."
                });
            }

            var result = await _service.GetDepartmentByIdAsync(id);

            if (result == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Department Not Found"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Department retrieved successfully.",
                Data = result
            });
        }

        // Update Department - Admin and HR
        [HttpPut]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> UpdateDepartment(UpdateDepartmentDto dto)
        {
            var result = await _service.UpdateDepartmentAsync(dto);

            if (result == "Department Not Found")
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = result
                });
            }

            if (result != "Department Updated Successfully")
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

        // Delete Department - Admin and HR
        [HttpDelete("{id}")]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Department ID is required."
                });
            }

            var result = await _service.DeleteDepartmentAsync(id);

            if (result == "Department Not Found")
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = result
                });
            }

            if (result != "Department Deleted Successfully")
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
    }
}
