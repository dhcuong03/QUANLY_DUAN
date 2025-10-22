using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDuAn.API.DTOs.ProjectMember;
using QuanLyDuAn.API.Models;
using System.Security.Claims;

namespace QuanLyDuAn.API.Controllers
{
    [Route("api/projects/{projectId}/members")]
    [ApiController]
    [Authorize(Roles = "Admin,Project Manager")] // Chỉ PM và Admin có quyền quản lý thành viên
    public class ProjectMembersController : ControllerBase
    {
        private readonly QuanLyDuAnDbContext _context;

        public ProjectMembersController(QuanLyDuAnDbContext context)
        {
            _context = context;
        }

        // Hàm tiện ích để lấy ID người dùng hiện tại từ token
        private int GetCurrentUserId()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                // Xử lý trường hợp không tìm thấy hoặc không hợp lệ, có thể ném ra một exception
                throw new InvalidOperationException("User ID not found in token.");
            }
            return userId;
        }

        /// <summary>
        /// Lấy danh sách tất cả thành viên của một dự án.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectMemberDetailDto>>> GetProjectMembers(int projectId)
        {
            if (!await _context.Projects.AnyAsync(p => p.Id == projectId))
            {
                return NotFound(new { message = "Project not found." });
            }

            var members = await _context.ProjectMembers
                .Where(pm => pm.ProjectId == projectId)
                .Include(pm => pm.User)
                .Include(pm => pm.ProjectRole)
                .Select(pm => new ProjectMemberDetailDto
                {
                    UserId = pm.UserId,
                    FullName = pm.User.FullName,
                    RoleName = pm.ProjectRole.Name,
                    JoinDate = pm.JoinDate.ToDateTime(TimeOnly.MinValue),
                    LeaveDate = pm.LeaveDate.HasValue ? pm.LeaveDate.Value.ToDateTime(TimeOnly.MinValue) : null,
                    IsActive = pm.IsActive ?? false
                })
                .ToListAsync();

            return Ok(members);
        }

        /// <summary>
        /// Thêm một thành viên mới vào dự án.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddMemberToProject(int projectId, AddProjectMemberDto addDto)
        {
            var project = await _context.Projects.FindAsync(projectId);
            if (project == null) return NotFound(new { message = "Project not found." });

            if (!await _context.Users.AnyAsync(u => u.Id == addDto.UserId)) return BadRequest(new { message = "User not found." });
            if (!await _context.ProjectRoles.AnyAsync(pr => pr.Id == addDto.ProjectRoleId)) return BadRequest(new { message = "Project role not found." });

            // Với xóa cứng, chúng ta chỉ cần kiểm tra xem họ đã tồn tại hay chưa.
            var alreadyExists = await _context.ProjectMembers
                .AnyAsync(pm => pm.ProjectId == projectId && pm.UserId == addDto.UserId);

            if (alreadyExists)
            {
                return BadRequest(new { message = "User is already a member of this project." });
            }

            var newMember = new ProjectMember
            {
                ProjectId = projectId,
                UserId = addDto.UserId,
                ProjectRoleId = addDto.ProjectRoleId,
                JoinDate = DateOnly.FromDateTime(addDto.JoinDate),
                IsActive = true
            };

            _context.ProjectMembers.Add(newMember);

            // Ghi lại lịch sử
            var projectRole = await _context.ProjectRoles.FindAsync(addDto.ProjectRoleId);
            var historyLog = new ProjectMemberHistory
            {
                ProjectId = projectId,
                UserId = addDto.UserId,
                Action = "Added",
                Details = $"Assigned role: {projectRole.Name}",
                ChangedByUserId = GetCurrentUserId(),
                ChangedAt = DateTime.UtcNow
            };
            _context.ProjectMemberHistories.Add(historyLog);

            await _context.SaveChangesAsync();

            return Ok(new { message = "Member added successfully." });
        }

        /// <summary>
        /// Xóa hoàn toàn một thành viên khỏi dự án (xóa cứng).
        /// </summary>
        [HttpDelete("{userId}")]
        public async Task<IActionResult> RemoveMemberFromProject(int projectId, int userId)
        {
            var member = await _context.ProjectMembers
               .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);

            if (member == null)
            {
                return NotFound(new { message = "Member not found in this project." });
            }

            // Ghi lại lịch sử TRƯỚC KHI xóa
            var historyLog = new ProjectMemberHistory
            {
                ProjectId = projectId,
                UserId = userId,
                Action = "Hard Deleted", // Ghi rõ là xóa cứng
                Details = "Member was permanently removed from the project.",
                ChangedByUserId = GetCurrentUserId(),
                ChangedAt = DateTime.UtcNow
            };
            _context.ProjectMemberHistories.Add(historyLog);

            // **THAY ĐỔI LOGIC: Xóa cứng thay vì xóa mềm**
            _context.ProjectMembers.Remove(member);

            await _context.SaveChangesAsync();

            return Ok(new { message = "Member permanently removed successfully." });
        }

        /// <summary>
        /// Lấy lịch sử thay đổi nhân sự của dự án.
        /// </summary>
        [HttpGet("history")]
        public async Task<ActionResult<IEnumerable<ProjectMemberHistoryDto>>> GetMemberHistory(int projectId)
        {
            if (!await _context.Projects.AnyAsync(p => p.Id == projectId))
            {
                return NotFound(new { message = "Project not found." });
            }

            var history = await _context.ProjectMemberHistories
                .Where(h => h.ProjectId == projectId)
                .Include(h => h.User)
                .Include(h => h.ChangedByUser)
                .Select(h => new ProjectMemberHistoryDto
                {
                    UserName = h.User.FullName,
                    Action = h.Action,
                    Details = h.Details,
                    ChangedByUserName = h.ChangedByUser.FullName,
                    ChangedAt = h.ChangedAt ?? DateTime.UtcNow
                })
                .OrderByDescending(h => h.ChangedAt)
                .ToListAsync();

            return Ok(history);
        }
    }
}

