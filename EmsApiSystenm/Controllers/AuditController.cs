using EmsApiSystem.BLL.Model;
using EMSBLL.Interfaces;
using EMSDAL.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmsApiSystem.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    public class AuditController : ControllerBase
    {
        private readonly IAuditService _auditService;

        public AuditController(IAuditService auditService)
        {
            _auditService = auditService;
        }

        //=========================================
        // Get All Audit Logs - Admin Only
        //=========================================

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _auditService.GetAllAsync();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Audit logs retrieved successfully.",
                Data = result
            });
        }
    }
}