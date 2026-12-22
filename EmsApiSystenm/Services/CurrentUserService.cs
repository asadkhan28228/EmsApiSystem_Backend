using EMSDAL.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace EmsApiSystem.PL.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(
            IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private HttpContext? Context =>
            _httpContextAccessor.HttpContext;

        public string? UserId =>
            Context?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? Context?.User.FindFirst("sub")?.Value;

        public string UserName =>
            Context?.User.Identity?.Name
            ?? Context?.User.FindFirst(ClaimTypes.Name)?.Value
            ?? Context?.User.FindFirst(ClaimTypes.Email)?.Value
            ?? Context?.User.FindFirst("email")?.Value
            ?? "Unknown";

        public string IpAddress =>
            Context?.Connection.RemoteIpAddress?.ToString()
            ?? "Unknown";
    }
}