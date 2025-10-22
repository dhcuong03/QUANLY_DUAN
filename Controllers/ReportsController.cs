using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDuAn.API.DTOs.Report;
using QuanLyDuAn.API.Models;
using System.Security.Claims;

namespace QuanLyDuAn.API.Controllers
{
    [Route("api/reports")]
    [ApiController]
    [Authorize] // Mọi báo cáo đều yêu cầu đăng nhập
    public class ReportsController : ControllerBase
    {
        private readonly QuanLyDuAnDbContext _context;

        public ReportsController(QuanLyDuAnDbContext context)
        {
            _context = context;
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
        /// Lấy thống kê tổng quan cho dashboard.
        /// Dữ liệu sẽ được lọc tự động dựa trên vai trò người dùng.
        /// </summary>
        [HttpGet("dashboard-summary")]
        [Authorize(Roles = "Admin,Project Manager,Viewer")]
        public async Task<ActionResult<DashboardSummaryDto>> GetDashboardSummary()
        {
            var currentUserRole = GetCurrentUserRole();
            var currentUserId = GetCurrentUserId();

            IQueryable<Project> projectsQuery = _context.Projects;

            // Nếu là PM, chỉ lấy các dự án mà họ quản lý
            if (currentUserRole == "Project Manager")
            {
                projectsQuery = _context.ProjectMembers
                    .Where(pm => pm.UserId == currentUserId && pm.ProjectRole.Name == "Project Manager" && pm.IsActive == true)
                    .Select(pm => pm.Project);
            }

            var projectsWithCosts = await projectsQuery
                .Select(p => new
                {
                    p.Status,
                    Budget = p.Budget ?? 0,
                    TotalCost = p.Costs.Sum(c => c.Amount)
                })
                .ToListAsync();

            var totalProjects = projectsWithCosts.Count;
            var activeProjects = projectsWithCosts.Count(p => p.Status == "Đang triển khai");
            var completedProjects = projectsWithCosts.Count(p => p.Status == "Hoàn thành");
            var projectsOverBudget = projectsWithCosts.Count(p => p.TotalCost > p.Budget && p.Budget > 0);
            var totalBudget = projectsWithCosts.Sum(p => p.Budget);
            var totalCost = projectsWithCosts.Sum(p => p.TotalCost);

            var summary = new DashboardSummaryDto
            {
                TotalProjects = totalProjects,
                ActiveProjects = activeProjects,
                CompletedProjects = completedProjects,
                TotalUsers = (currentUserRole == "Admin" || currentUserRole == "Viewer") ? await _context.Users.CountAsync() : 0,
                ProjectsOverBudget = projectsOverBudget,
                TotalBudgetOfAllProjects = totalBudget,
                TotalCostOfAllProjects = totalCost
            };

            return Ok(summary);
        }

        /// <summary>
        /// Báo cáo tổng hợp số lượng dự án theo khách hàng và loại dự án.
        /// </summary>
        [HttpGet("project-distribution")]
        [Authorize(Roles = "Admin,Viewer")]
        public async Task<IActionResult> GetProjectDistribution()
        {
            var byCustomer = await _context.Projects
                .Where(p => p.Customer != null)
                .GroupBy(p => p.Customer!.Name)
                .Select(g => new ProjectCountByCustomerDto
                {
                    CustomerName = g.Key,
                    ProjectCount = g.Count()
                })
                .OrderByDescending(x => x.ProjectCount)
                .ToListAsync();

            var byType = await _context.Projects
                .Where(p => p.ProjectType != null)
                .GroupBy(p => p.ProjectType!.Name)
                .Select(g => new ProjectCountByTypeDto
                {
                    ProjectTypeName = g.Key,
                    ProjectCount = g.Count()
                })
                .OrderByDescending(x => x.ProjectCount)
                .ToListAsync();

            return Ok(new { byCustomer, byType });
        }

        /// <summary>
        /// Thống kê chi phí theo từng phòng ban (dựa trên phòng ban của PM).
        /// </summary>
        [HttpGet("cost-by-department")]
        [Authorize(Roles = "Admin,Viewer")]
        public async Task<ActionResult<IEnumerable<CostByDepartmentDto>>> GetCostByDepartment()
        {
            // Bước 1: Lấy tất cả dữ liệu cần thiết từ DB một cách bất đồng bộ
            var allCosts = await _context.Costs
                .Include(c => c.Project)
                    .ThenInclude(p => p.ProjectMembers)
                        .ThenInclude(pm => pm.ProjectRole) // Include ProjectRole để kiểm tra tên
                .Include(c => c.Project)
                    .ThenInclude(p => p.ProjectMembers)
                        .ThenInclude(pm => pm.User)
                            .ThenInclude(u => u.Department)
                .ToListAsync();

            // Bước 2: Xử lý nhóm và tính toán trong bộ nhớ (đồng bộ)
            var costsByDepartment = allCosts
                .GroupBy(c => c.Project.ProjectMembers
                                .FirstOrDefault(pm => pm.ProjectRole.Name == "Project Manager" && pm.User?.Department != null)?
                                .User.Department!.Name)
                .Where(g => g.Key != null) // Lọc ra các dự án không có PM hoặc PM không có phòng ban
                .Select(g => new CostByDepartmentDto
                {
                    DepartmentName = g.Key!,
                    TotalCost = g.Sum(c => c.Amount)
                })
                .OrderByDescending(d => d.TotalCost)
                .ToList();

            return Ok(costsByDepartment);
        }

        /// <summary>
        /// Báo cáo KPI của tất cả nhân sự.
        /// </summary>
        [HttpGet("user-kpis")]
        [Authorize(Roles = "Admin,Project Manager")]
        public async Task<ActionResult<IEnumerable<UserKpiDto>>> GetUserKpis()
        {
            var userKpis = await _context.Users
                .Select(u => new UserKpiDto
                {
                    UserId = u.Id,
                    FullName = u.FullName,
                    ActiveProjectsCount = u.ProjectMembers.Count(pm => pm.IsActive == true),
                    TotalTasksAssigned = u.TaskDbs.Count(),
                    CompletedTasksCount = u.TaskDbs.Count(t => t.Status == "Done"),
                    CompletionRate = u.TaskDbs.Any() ?
                                     (double)u.TaskDbs.Count(t => t.Status == "Done") / u.TaskDbs.Count() * 100
                                     : 0
                })
                .OrderByDescending(kpi => kpi.ActiveProjectsCount)
                .ThenByDescending(kpi => kpi.CompletionRate)
                .ToListAsync();

            return Ok(userKpis);
        }
    }
}

