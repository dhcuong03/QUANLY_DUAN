using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDuAn.API.DTOs.Milestone;
using QuanLyDuAn.API.Models;

namespace QuanLyDuAn.API.Controllers
{
    [Route("api/projects/{projectId}/milestones")]
    [ApiController]
    [Authorize] // Yêu cầu đăng nhập
    public class MilestonesController : ControllerBase
    {
        private readonly QuanLyDuAnDbContext _context;

        public MilestonesController(QuanLyDuAnDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy tất cả các milestone của một dự án.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MilestoneDetailDto>>> GetMilestones(int projectId)
        {
            if (!await _context.Projects.AnyAsync(p => p.Id == projectId))
                return NotFound(new { message = "Project not found." });

            var milestones = await _context.Milestones
                .Where(m => m.ProjectId == projectId)
                .Select(m => new MilestoneDetailDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    StartDate = m.StartDate.HasValue ? m.StartDate.Value.ToDateTime(TimeOnly.MinValue) : null,
                    EndDate = m.EndDate.HasValue ? m.EndDate.Value.ToDateTime(TimeOnly.MinValue) : null,
                    ProgressPercentage = m.ProgressPercentage ?? 0
                })
                .ToListAsync();

            return Ok(milestones);
        }

        /// <summary>
        /// Tạo một milestone mới cho dự án.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Project Manager")]
        public async Task<ActionResult<MilestoneDetailDto>> CreateMilestone(int projectId, CreateMilestoneDto createDto)
        {
            if (!await _context.Projects.AnyAsync(p => p.Id == projectId))
                return NotFound(new { message = "Project not found." });

            var milestone = new Milestone
            {
                ProjectId = projectId,
                Name = createDto.Name,
                StartDate = createDto.StartDate.HasValue ? DateOnly.FromDateTime(createDto.StartDate.Value) : null,
                EndDate = createDto.EndDate.HasValue ? DateOnly.FromDateTime(createDto.EndDate.Value) : null,
                ProgressPercentage = 0
            };

            _context.Milestones.Add(milestone);
            await _context.SaveChangesAsync();

            var resultDto = new MilestoneDetailDto
            {
                Id = milestone.Id,
                Name = milestone.Name,
                StartDate = createDto.StartDate,
                EndDate = createDto.EndDate,
                ProgressPercentage = 0
            };

            return CreatedAtAction(nameof(GetMilestones), new { projectId = projectId }, resultDto);
        }

        /// <summary>
        /// Cập nhật thông tin một milestone.
        /// </summary>
        [HttpPut("{milestoneId}")]
        [Authorize(Roles = "Admin,Project Manager")]
        public async Task<IActionResult> UpdateMilestone(int projectId, int milestoneId, UpdateMilestoneDto updateDto)
        {
            var milestone = await _context.Milestones
                .FirstOrDefaultAsync(m => m.Id == milestoneId && m.ProjectId == projectId);

            if (milestone == null)
                return NotFound(new { message = "Milestone not found in this project." });

            milestone.Name = updateDto.Name;
            milestone.StartDate = updateDto.StartDate.HasValue ? DateOnly.FromDateTime(updateDto.StartDate.Value) : null;
            milestone.EndDate = updateDto.EndDate.HasValue ? DateOnly.FromDateTime(updateDto.EndDate.Value) : null;
            milestone.ProgressPercentage = updateDto.ProgressPercentage;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Xóa một milestone.
        /// </summary>
        [HttpDelete("{milestoneId}")]
        [Authorize(Roles = "Admin,Project Manager")]
        public async Task<IActionResult> DeleteMilestone(int projectId, int milestoneId)
        {
            var milestone = await _context.Milestones
                .FirstOrDefaultAsync(m => m.Id == milestoneId && m.ProjectId == projectId);

            if (milestone == null)
                return NotFound(new { message = "Milestone not found." });

            // Cần kiểm tra xem milestone có task nào không trước khi xóa
            if (await _context.TaskDbs.AnyAsync(t => t.MilestoneId == milestoneId))
            {
                return BadRequest(new { message = "Cannot delete milestone with associated tasks." });
            }

            _context.Milestones.Remove(milestone);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
