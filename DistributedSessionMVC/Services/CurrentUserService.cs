using DistributedSessionMVC.Services;
using System.Security.Claims;

namespace DistributedSessionMVC.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? User =>
            _httpContextAccessor.HttpContext?.User;

        public bool IsAuthenticated =>
            User?.Identity?.IsAuthenticated ?? false;

        public string? UserId =>
            User?.FindFirstValue(ClaimTypes.NameIdentifier);

        public string? UserName =>
            User?.FindFirstValue(ClaimTypes.Name)
            ?? User?.Identity?.Name;

        public IReadOnlyList<string> Roles =>
            User?
                .FindAll(ClaimTypes.Role)
                .Select(r => r.Value)
                .ToList()
            ?? new List<string>();

        public bool IsInRole(string role) =>
            Roles.Contains(role);
    }
}





