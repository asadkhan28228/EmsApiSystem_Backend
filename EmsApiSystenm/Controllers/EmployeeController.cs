using EmsApiSystem.BLL.Dto.Employee;
using EMSBLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace EMSAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
         {

                private readonly IEmployeeService _service;

                public EmployeeController(IEmployeeService service)
                {
                   _service = service;
                }       

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddEmployee(AddEmployeeDto dto)
        {
             var result = await _service.AddEmployeeAsync(dto);

             return Ok(result);
        }

            [HttpGet]
            public async Task<IActionResult> GetAllEmployees()
            {
                 var result = await _service.GetAllEmployeesAsync();

                 return Ok(result);
            }


        [HttpGet("{id}")]
     
        public async Task<IActionResult> GetEmployeeById(int id)
            {
                 var result = await _service.GetEmployeeByIdAsync(id);

            if (result == null)
            {
                return NotFound("Employee Not Found");
            }

            return Ok(result);
            }

         [HttpPut]
        public async Task<IActionResult> UpdateEmployee(UpdateEmployeeDto dto)
           
            {
                var result = await _service.UpdateEmployeeAsync(dto);

                 return Ok(result);
            }
        [HttpDelete("{id}")]
         public async Task<IActionResult> DeleteEmployee(int id)
         {
            var result = await _service.DeleteEmployeeAsync(id);

            return Ok(result);
         }

         [HttpGet("search")]
        public async Task<IActionResult> SearchEmployees([FromQuery] EmployeeQueryDto dto)
         {
            var result = await _service.SearchEmployeesAsync(dto);

            return Ok(result);
         }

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

            return Ok(total);
        }
    }
}