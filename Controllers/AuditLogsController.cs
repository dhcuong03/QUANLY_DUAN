using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDuAn.API.DTOs.AuditLog;
using QuanLyDuAn.API.Models;

namespace QuanLyDuAn.API.Controllers
{
    [Route("api/audit-logs")]
    [ApiController]
    [Authorize(Roles = "Admin")] // Chỉ Admin có quyền truy cập
    public class AuditLogsController : ControllerBase
    {
        private readonly QuanLyDuAnDbContext _context;

        public AuditLogsController(QuanLyDuAnDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy danh sách nhật ký hệ thống (có phân trang).
        /// </summary>
        /// <param name="pageNumber">Số trang, bắt đầu từ 1</param>
        /// <param name="pageSize">Số lượng mục trên mỗi trang</param>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuditLogDto>>> GetAuditLogs([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var logs = await _context.AuditLogs
                .Include(l => l.User)
                .OrderByDescending(l => l.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new AuditLogDto
                {
                    Id = l.Id,
                    UserName = l.User != null ? l.User.FullName : "System",
                    ActionType = l.ActionType,
                    TargetId = l.TargetId,
                    Details = l.Details,
                    CreatedAt = l.CreatedAt ?? DateTime.UtcNow
                })
                .ToListAsync();

            return Ok(logs);
        }
    }
}
