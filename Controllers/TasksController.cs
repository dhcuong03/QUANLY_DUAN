using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDuAn.API.DTOs.Task;
using QuanLyDuAn.API.Models;

namespace QuanLyDuAn.API.Controllers
{
    [Route("api/projects/{projectId}/tasks")]
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly QuanLyDuAnDbContext _context;

        public TasksController(QuanLyDuAnDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy tất cả các task của một dự án.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskDetailDto>>> GetTasksForProject(int projectId)
        {
            if (!await _context.Projects.AnyAsync(p => p.Id == projectId))
                return NotFound(new { message = "Project not found." });

            var tasks = await _context.TaskDbs
                .Where(t => t.ProjectId == projectId)
                .Include(t => t.Assignee) // Lấy thông tin người được giao
                .Select(t => new TaskDetailDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    AssigneeId = t.AssigneeId,
                    AssigneeName = t.Assignee != null ? t.Assignee.FullName : null,
                    DueDate = t.DueDate.HasValue ? t.DueDate.Value.ToDateTime(TimeOnly.MinValue) : null,
                    Priority = t.Priority ?? 2,
                    MilestoneId = t.MilestoneId,
                    CreatedAt = t.CreatedAt ?? DateTime.MinValue,
                    UpdatedAt = t.UpdatedAt ?? DateTime.MinValue
                })
                .ToListAsync();

            return Ok(tasks);
        }

        /// <summary>
        /// Tạo một task mới cho dự án.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Project Manager")]
        public async Task<ActionResult<TaskDetailDto>> CreateTask(int projectId, CreateTaskDto createDto)
        {
            if (!await _context.Projects.AnyAsync(p => p.Id == projectId))
                return NotFound(new { message = "Project not found." });

            // Kiểm tra tùy chọn xem người được giao có phải là thành viên của dự án không
            if (createDto.AssigneeId.HasValue && !await _context.ProjectMembers.AnyAsync(pm => pm.ProjectId == projectId && pm.UserId == createDto.AssigneeId && pm.IsActive == true))
            {
                return BadRequest(new { message = "Assignee is not an active member of this project." });
            }

            var task = new TaskDb
            {
                ProjectId = projectId,
                Title = createDto.Title,
                Description = createDto.Description,
                Status = "To Do", // Trạng thái mặc định
                AssigneeId = createDto.AssigneeId,
                DueDate = createDto.DueDate.HasValue ? DateOnly.FromDateTime(createDto.DueDate.Value) : null,
                Priority = createDto.Priority,
                MilestoneId = createDto.MilestoneId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.TaskDbs.Add(task);
            await _context.SaveChangesAsync();

            var resultDto = await _context.TaskDbs.Where(t => t.Id == task.Id)
                .Include(t => t.Assignee)
                .Select(t => new TaskDetailDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    AssigneeId = t.AssigneeId,
                    AssigneeName = t.Assignee != null ? t.Assignee.FullName : null,
                    DueDate = t.DueDate.HasValue ? t.DueDate.Value.ToDateTime(TimeOnly.MinValue) : null,
                    Priority = t.Priority ?? 2,
                    MilestoneId = t.MilestoneId,
                    CreatedAt = t.CreatedAt ?? DateTime.MinValue,
                    UpdatedAt = t.UpdatedAt ?? DateTime.MinValue
                }).FirstAsync();

            return CreatedAtAction(nameof(GetTasksForProject), new { projectId = projectId }, resultDto);
        }
    }
}

// Controller riêng để quản lý các task cụ thể, giúp route gọn hơn
[Route("api/tasks")]
[ApiController]
[Authorize]
public class TaskManagementController : ControllerBase
{
    private readonly QuanLyDuAnDbContext _context;
    public TaskManagementController(QuanLyDuAnDbContext context) { _context = context; }

    /// <summary>
    /// Cập nhật trạng thái của một task.
    /// </summary>
    [HttpPut("{taskId}/status")]
    [Authorize(Roles = "Admin,Project Manager,Member")] // Cho phép cả member tự cập nhật task của mình
    public async Task<IActionResult> UpdateTaskStatus(int taskId, UpdateTaskStatusDto statusDto)
    {
        var task = await _context.TaskDbs.FindAsync(taskId);
        if (task == null) return NotFound(new { message = "Task not found." });

        // TODO: Có thể thêm kiểm tra xem người cập nhật có phải là người được giao việc không

        task.Status = statusDto.Status;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>
    /// Cập nhật toàn bộ thông tin của một task.
    /// </summary>
    [HttpPut("{taskId}")]
    [Authorize(Roles = "Admin,Project Manager")]
    public async Task<IActionResult> UpdateTask(int taskId, UpdateTaskDto updateDto)
    {
        var task = await _context.TaskDbs.FindAsync(taskId);
        if (task == null) return NotFound(new { message = "Task not found." });

        // Kiểm tra assignee
        if (updateDto.AssigneeId.HasValue && !await _context.ProjectMembers.AnyAsync(pm => pm.ProjectId == task.ProjectId && pm.UserId == updateDto.AssigneeId && pm.IsActive == true))
        {
            return BadRequest(new { message = "Assignee is not an active member of this project." });
        }

        task.Title = updateDto.Title;
        task.Description = updateDto.Description;
        task.AssigneeId = updateDto.AssigneeId;
        task.DueDate = updateDto.DueDate.HasValue ? DateOnly.FromDateTime(updateDto.DueDate.Value) : null;
        task.Priority = updateDto.Priority;
        task.Status = updateDto.Status;
        task.MilestoneId = updateDto.MilestoneId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>
    /// Xóa một task.
    /// </summary>
    [HttpDelete("{taskId}")]
    [Authorize(Roles = "Admin,Project Manager")]
    public async Task<IActionResult> DeleteTask(int taskId)
    {
        var task = await _context.TaskDbs.FindAsync(taskId);
        if (task == null) return NotFound(new { message = "Task not found." });

        _context.TaskDbs.Remove(task);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
