using QuanLyDuAn.API.Models;
using System.Security.Claims;

namespace QuanLyDuAn.API.Services
{
    public class AuditLogService
    {
        private readonly QuanLyDuAnDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditLogService(QuanLyDuAnDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogActionAsync(string actionType, string targetId, string details)
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault(c => c.Type == "userId");

            // Chỉ ghi log nếu người dùng đã được xác thực
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out var userId))
            {
                var log = new AuditLog
                {
                    UserId = userId,
                    ActionType = actionType,
                    TargetId = targetId,
                    Details = details,
                    IpAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString(),
                    CreatedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync();
            }
        }
    }
}

