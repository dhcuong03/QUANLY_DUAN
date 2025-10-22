using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDuAn.API.DTOs.Report;
using QuanLyDuAn.API.Models;
using QuanLyDuAn.API.Services; // Thêm using cho service
using System.Security.Claims;

namespace QuanLyDuAn.API.Controllers
{
    // Controller riêng cho các báo cáo theo từng dự án để giữ cấu trúc route hợp lý
    [Route("api/projects/{projectId}/reports")]
    [ApiController]
    [Authorize]
    public class ProjectReportsController : ControllerBase
    {
        private readonly QuanLyDuAnDbContext _context;
        private readonly ExcelExportService _excelExportService; // Thêm service

        public ProjectReportsController(QuanLyDuAnDbContext context, ExcelExportService excelExportService) // Inject service
        {
            _context = context;
            _excelExportService = excelExportService;
        }

        // --- Helper methods to get user info from token ---
        private int GetCurrentUserId()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                throw new InvalidOperationException("User ID not found or invalid in token.");
            }
            return userId;
        }

        private string GetCurrentUserRole()
        {
            var roleClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
            return roleClaim?.Value ?? string.Empty;
        }

        /// <summary>
        /// Lấy phân phối trạng thái công việc của một dự án.
        /// (Dành cho tất cả thành viên trong dự án)
        /// </summary>
        [HttpGet("task-status")]
        public async Task<ActionResult<IEnumerable<TaskStatusCountDto>>> GetTaskStatusDistribution(int projectId)
        {
            if (!await _context.Projects.AnyAsync(p => p.Id == projectId))
                return NotFound(new { message = "Project not found." });

            var currentUserId = GetCurrentUserId();
            var currentUserRole = GetCurrentUserRole();

            if (currentUserRole != "Admin")
            {
                var isMember = await _context.ProjectMembers.AnyAsync(pm => pm.ProjectId == projectId && pm.UserId == currentUserId && pm.IsActive == true);
                if (!isMember)
                {
                    return Forbid();
                }
            }

            var distribution = await _context.TaskDbs
                .Where(t => t.ProjectId == projectId)
                .GroupBy(t => t.Status)
                .Select(g => new TaskStatusCountDto
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            return Ok(distribution);
        }

        /// <summary>
        /// Lấy dữ liệu chi phí tích lũy theo thời gian cho một dự án.
        /// (Chỉ dành cho Admin và PM của dự án)
        /// </summary>
        [HttpGet("cost-over-time")]
        [Authorize(Roles = "Admin,Project Manager")]
        public async Task<ActionResult<IEnumerable<CostOverTimeDataPointDto>>> GetCostOverTime(int projectId)
        {
            if (!await _context.Projects.AnyAsync(p => p.Id == projectId))
                return NotFound(new { message = "Project not found." });

            var currentUserId = GetCurrentUserId();
            var currentUserRole = GetCurrentUserRole();

            if (currentUserRole == "Project Manager")
            {
                var isProjectManagerOfThisProject = await _context.ProjectMembers
                    .AnyAsync(pm => pm.ProjectId == projectId &&
                                    pm.UserId == currentUserId &&
                                    pm.ProjectRole.Name == "Project Manager" &&
                                    pm.IsActive == true);

                if (!isProjectManagerOfThisProject)
                {
                    return Forbid();
                }
            }

            var costs = await _context.Costs
                .Where(c => c.ProjectId == projectId)
                .OrderBy(c => c.IncurredDate)
                .Select(c => new { c.IncurredDate, c.Amount })
                .ToListAsync();

            var cumulativeData = new List<CostOverTimeDataPointDto>();
            decimal cumulativeCost = 0;

            foreach (var cost in costs)
            {
                cumulativeCost += cost.Amount;
                cumulativeData.Add(new CostOverTimeDataPointDto
                {
                    Date = cost.IncurredDate.ToDateTime(TimeOnly.MinValue),
                    CumulativeCost = cumulativeCost
                });
            }

            var dailyAggregated = cumulativeData
                .GroupBy(c => c.Date.Date)
                .Select(g => new CostOverTimeDataPointDto
                {
                    Date = g.Key,
                    CumulativeCost = g.Max(x => x.CumulativeCost)
                })
                .OrderBy(d => d.Date)
                .ToList();

            return Ok(dailyAggregated);
        }

        /// <summary>
        /// So sánh hiệu suất dự án (Tiến độ vs Chi phí).
        /// </summary>
        [HttpGet("performance")]
        [Authorize(Roles = "Admin,Project Manager")]
        public async Task<ActionResult<ProjectPerformanceDto>> GetProjectPerformance(int projectId)
        {
            var project = await _context.Projects
                .Select(p => new { p.Id, p.ProgressPercentage, p.Budget, TotalCost = p.Costs.Sum(c => c.Amount) })
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null)
            {
                return NotFound(new { message = "Project not found." });
            }

            // Logic phân quyền tương tự như các báo cáo khác
            var currentUserId = GetCurrentUserId();
            var currentUserRole = GetCurrentUserRole();
            if (currentUserRole == "Project Manager")
            {
                var isProjectManager = await _context.ProjectMembers.AnyAsync(pm => pm.ProjectId == projectId && pm.UserId == currentUserId && pm.ProjectRole.Name == "Project Manager" && pm.IsActive == true);
                if (!isProjectManager)
                {
                    return Forbid();
                }
            }

            var performance = new ProjectPerformanceDto
            {
                ProjectId = project.Id,
                ProgressPercentage = project.ProgressPercentage ?? 0, // Sửa lỗi 2: Xử lý giá trị null
                Budget = project.Budget ?? 0,
                TotalCost = project.TotalCost,
                CostPerformanceIndex = (project.Budget > 0) ? (double)project.TotalCost / (double)project.Budget : 0 // Sửa lỗi 1: Đổi tên thuộc tính
            };

            return Ok(performance);
        }

        /// <summary>
        /// Xuất báo cáo chi tiết dự án ra file Excel.
        /// (Chỉ dành cho Admin và PM của dự án)
        /// </summary>
        [HttpGet("export-excel")]
        [Authorize(Roles = "Admin,Project Manager")]
        public async Task<IActionResult> ExportProjectDetailsToExcel(int projectId)
        {
            var project = await _context.Projects
                .Include(p => p.Milestones)
                .Include(p => p.TaskDbs)
                    .ThenInclude(t => t.Assignee) // Lấy thông tin người được giao việc
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null)
            {
                return NotFound(new { message = "Project not found." });
            }

            var currentUserId = GetCurrentUserId();
            var currentUserRole = GetCurrentUserRole();

            // Áp dụng logic phân quyền tương tự
            if (currentUserRole == "Project Manager")
            {
                var isProjectManagerOfThisProject = await _context.ProjectMembers
                    .AnyAsync(pm => pm.ProjectId == projectId &&
                                    pm.UserId == currentUserId &&
                                    pm.ProjectRole.Name == "Project Manager" &&
                                    pm.IsActive == true);

                if (!isProjectManagerOfThisProject)
                {
                    return Forbid();
                }
            }

            var excelBytes = _excelExportService.ExportProjectDetailsToExcel(project);
            string fileName = $"Project_Report_{project.ProjectCode}_{DateTime.Now:yyyyMMdd}.xlsx";

            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}

