using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDuAn.API.DTOs.Project;
using QuanLyDuAn.API.Models;
using QuanLyDuAn.API.Services;

namespace QuanLyDuAn.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Yêu cầu xác thực cho tất cả các endpoint
    public class ProjectsController : ControllerBase
    {
        private readonly QuanLyDuAnDbContext _context;
        private readonly ProjectCodeService _projectCodeService;
        private readonly AuditLogService _auditLogService; // **BỔ SUNG**

        // **CẬP NHẬT CONSTRUCTOR ĐỂ NHẬN AUDITLOGSERVICE**
        public ProjectsController(QuanLyDuAnDbContext context, ProjectCodeService projectCodeService, AuditLogService auditLogService)
        {
            _context = context;
            _projectCodeService = projectCodeService;
            _auditLogService = auditLogService; // **BỔ SUNG**
        }

        // GET: api/Projects
        [HttpGet]
        [Authorize(Roles = "Admin,Project Manager,Member,Viewer")]
        public async Task<ActionResult<IEnumerable<ProjectDetailDto>>> GetProjects()
        {
            return await _context.Projects
                .Include(p => p.Customer)
                .Include(p => p.ProjectType)
                .Select(p => new ProjectDetailDto
                {
                    Id = p.Id,
                    ProjectCode = p.ProjectCode,
                    Name = p.Name,
                    CustomerName = p.Customer.Name,
                    ProjectTypeName = p.ProjectType.Name,
                    Status = p.Status,
                    StartDate = p.StartDate.ToDateTime(TimeOnly.MinValue),
                    EndDate = p.EndDate.ToDateTime(TimeOnly.MinValue),
                    Budget = p.Budget ?? 0,
                    Description = p.Description,
                    CreatedAt = p.CreatedAt ?? DateTime.MinValue
                })
                .ToListAsync();
        }

        // GET: api/Projects/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Project Manager,Member,Viewer")]
        public async Task<ActionResult<ProjectDetailDto>> GetProject(int id)
        {
            var project = await _context.Projects
                .Include(p => p.Customer)
                .Include(p => p.ProjectType)
                .Where(p => p.Id == id)
                .Select(p => new ProjectDetailDto
                {
                    Id = p.Id,
                    ProjectCode = p.ProjectCode,
                    Name = p.Name,
                    CustomerName = p.Customer.Name,
                    ProjectTypeName = p.ProjectType.Name,
                    Status = p.Status,
                    StartDate = p.StartDate.ToDateTime(TimeOnly.MinValue),
                    EndDate = p.EndDate.ToDateTime(TimeOnly.MinValue),
                    Budget = p.Budget ?? 0,
                    Description = p.Description,
                    CreatedAt = p.CreatedAt ?? DateTime.MinValue
                })
                .FirstOrDefaultAsync();

            if (project == null)
            {
                return NotFound();
            }

            return Ok(project);
        }


        // POST: api/Projects
        [HttpPost]
        [Authorize(Roles = "Admin,Project Manager")]
        public async Task<ActionResult<Project>> CreateProject(CreateProjectDto createProjectDto)
        {
            if (createProjectDto.EndDate < createProjectDto.StartDate)
            {
                return BadRequest(new { message = "End date must be after start date." });
            }

            // Sử dụng một biến project duy nhất để dễ quản lý
            var project = new Project
            {
                Name = createProjectDto.Name,
                CustomerId = createProjectDto.CustomerId,
                ProjectTypeId = createProjectDto.ProjectTypeId,
                StartDate = DateOnly.FromDateTime(createProjectDto.StartDate),
                EndDate = DateOnly.FromDateTime(createProjectDto.EndDate),
                Budget = createProjectDto.Budget,
                Description = createProjectDto.Description,
                Status = "Khởi tạo",
                ProgressPercentage = 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            if (string.IsNullOrEmpty(createProjectDto.ProjectCode))
            {
                // Sửa lại tên phương thức cho đúng với service
                project.ProjectCode = await _projectCodeService.GenerateNextProjectCodeAsync(project);
            }
            else
            {
                project.ProjectCode = createProjectDto.ProjectCode;
                if (await _context.Projects.AnyAsync(p => p.ProjectCode == project.ProjectCode))
                {
                    return BadRequest(new { message = $"Project code '{project.ProjectCode}' already exists." });
                }
            }

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            // *** GHI LẠI NHẬT KÝ HỆ THỐNG ***
            await _auditLogService.LogActionAsync("Create Project", $"Project:{project.Id}", $"Dự án '{project.Name}' đã được tạo.");

            return CreatedAtAction(nameof(GetProject), new { id = project.Id }, project);
        }

        // PUT: api/Projects/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Project Manager")]
        public async Task<IActionResult> UpdateProject(int id, UpdateProjectDto updateProjectDto)
        {
            var project = await _context.Projects.FindAsync(id);

            if (project == null)
            {
                return NotFound();
            }

            if (updateProjectDto.EndDate < updateProjectDto.StartDate)
            {
                return BadRequest(new { message = "End date must be after start date." });
            }

            project.Name = updateProjectDto.Name;
            project.CustomerId = updateProjectDto.CustomerId;
            project.ProjectTypeId = updateProjectDto.ProjectTypeId;
            project.StartDate = DateOnly.FromDateTime(updateProjectDto.StartDate);
            project.EndDate = DateOnly.FromDateTime(updateProjectDto.EndDate);
            project.Budget = updateProjectDto.Budget;
            project.Description = updateProjectDto.Description;
            project.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // *** GHI LẠI NHẬT KÝ HỆ THỐNG ***
            await _auditLogService.LogActionAsync("Update Project", $"Project:{project.Id}", "Thông tin dự án đã được cập nhật.");

            return NoContent();
        }


        // PUT: api/Projects/{id}/status
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin,Project Manager")]
        public async Task<IActionResult> UpdateProjectStatus(int id, [FromBody] UpdateProjectStatusDto statusDto)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            var validStatuses = new[] { "Khởi tạo", "Đang triển khai", "Hoàn thành", "Tạm dừng", "Hủy", "Đóng" };
            if (!validStatuses.Contains(statusDto.Status))
            {
                return BadRequest(new { message = "Invalid status value." });
            }

            project.Status = statusDto.Status;
            project.UpdatedAt = DateTime.UtcNow; // Thêm dòng này để cập nhật thời gian
            await _context.SaveChangesAsync();

            // *** GHI LẠI NHẬT KÝ HỆ THỐNG ***
            await _auditLogService.LogActionAsync("Update Project Status", $"Project:{project.Id}", $"Trạng thái dự án đã được đổi thành '{statusDto.Status}'.");

            return Ok(new { message = "Project status updated successfully." });
        }
    }
}

