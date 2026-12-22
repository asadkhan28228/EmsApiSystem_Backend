
using EmsApiSystem.BLL.Dto.Designation;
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
    public class DesignationController : ControllerBase
    {
        private readonly IDesignationService _service;

        public DesignationController(IDesignationService service)
        {
            _service = service;
        }

        // Add Designation - Admin and HR
        [HttpPost]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> AddDesignation(AddDesignationDto dto)
        {
            var result = await _service.AddDesignationAsync(dto);

            if (result != "Designation Added Successfully")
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

        // Get All Designations - All roles
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllDesignationsAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Designations retrieved successfully.",
                Data = result
            });
        }

        // Get Designation By ID - All roles
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Designation ID is required."
                });
            }

            var result = await _service.GetDesignationByIdAsync(id);

            if (result == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Designation Not Found"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Designation retrieved successfully.",
                Data = result
            });
        }

        // Update Designation - Admin and HR
        [HttpPut]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> Update(UpdateDesignationDto dto)
        {
            var result = await _service.UpdateDesignationAsync(dto);

            if (result == "Designation Not Found")
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = result
                });
            }

            if (result != "Designation Updated Successfully")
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

        // Delete Designation - Admin and HR
        [HttpDelete("{id}")]
        [Authorize(Roles = Roles.Admin + "," + Roles.HR)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid Designation ID is required."
                });
            }

            var result = await _service.DeleteDesignationAsync(id);

            if (result == "Designation Not Found")
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = result
                });
            }

            if (result != "Designation Deleted Successfully")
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
