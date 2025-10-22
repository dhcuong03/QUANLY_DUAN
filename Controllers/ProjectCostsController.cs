using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDuAn.API.DTOs.Cost;
using QuanLyDuAn.API.Models;

namespace QuanLyDuAn.API.Controllers
{
    [Route("api/projects/{projectId}/costs")]
    [ApiController]
    [Authorize(Roles = "Admin,Project Manager")]
    public class ProjectCostsController : ControllerBase
    {
        private readonly QuanLyDuAnDbContext _context;

        public ProjectCostsController(QuanLyDuAnDbContext context)
        {
            _context = context;
        }

        // GET: api/projects/{projectId}/costs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CostDetailDto>>> GetProjectCosts(int projectId)
        {
            if (!await _context.Projects.AnyAsync(p => p.Id == projectId))
                return NotFound(new { message = "Project not found." });

            var costs = await _context.Costs
                .Where(c => c.ProjectId == projectId)
                .Include(c => c.CostCategory)
                .Select(c => new CostDetailDto
                {
                    Id = c.Id,
                    CostCategoryName = c.CostCategory.Name,
                    Amount = c.Amount,
                    IncurredDate = c.IncurredDate.ToDateTime(TimeOnly.MinValue),
                    Description = c.Description,
                    CreatedAt = c.CreatedAt ?? DateTime.MinValue
                })
                .OrderByDescending(c => c.IncurredDate)
                .ToListAsync();

            return Ok(costs);
        }

        // POST: api/projects/{projectId}/costs
        [HttpPost]
        public async Task<ActionResult<CostDetailDto>> AddCostToProject(int projectId, CreateCostDto createDto)
        {
            var project = await _context.Projects.FindAsync(projectId);
            if (project == null) return NotFound(new { message = "Project not found." });

            if (!await _context.CostCategories.AnyAsync(cc => cc.Id == createDto.CostCategoryId))
                return BadRequest(new { message = "Cost category not found." });

            var newCost = new Cost
            {
                ProjectId = projectId,
                CostCategoryId = createDto.CostCategoryId,
                Amount = createDto.Amount,
                IncurredDate = DateOnly.FromDateTime(createDto.IncurredDate),
                Description = createDto.Description,
                CreatedAt = DateTime.UtcNow
            };

            _context.Costs.Add(newCost);
            await _context.SaveChangesAsync();

            var createdCostDto = await _context.Costs
                .Where(c => c.Id == newCost.Id)
                .Include(c => c.CostCategory)
                .Select(c => new CostDetailDto
                {
                    Id = c.Id,
                    CostCategoryName = c.CostCategory.Name,
                    Amount = c.Amount,
                    IncurredDate = c.IncurredDate.ToDateTime(TimeOnly.MinValue),
                    Description = c.Description,
                    CreatedAt = c.CreatedAt ?? DateTime.MinValue
                })
                .FirstAsync();

            return CreatedAtAction(nameof(GetProjectCosts), new { projectId = projectId }, createdCostDto);
        }

        // GET: api/projects/{projectId}/costs/summary
        [HttpGet("summary")]
        public async Task<ActionResult<ProjectCostSummaryDto>> GetCostSummary(int projectId)
        {
            var project = await _context.Projects.FindAsync(projectId);
            if (project == null) return NotFound(new { message = "Project not found." });

            var totalCost = await _context.Costs
                .Where(c => c.ProjectId == projectId)
                .SumAsync(c => c.Amount);

            var budget = project.Budget ?? 0;
            var remaining = budget - totalCost;
            var isOverBudget = totalCost > budget;

            var summary = new ProjectCostSummaryDto
            {
                ProjectId = project.Id,
                ProjectName = project.Name,
                Budget = budget,
                TotalCost = totalCost,
                RemainingBudget = remaining,
                IsOverBudget = isOverBudget,
                OverBudgetAmount = isOverBudget ? totalCost - budget : 0,
                WarningMessage = isOverBudget ? $"Warning: Project has exceeded budget by {totalCost - budget:N0} VND." : "Project is within budget."
            };

            return Ok(summary);
        }

        [HttpPut("{costId}")]
        public async Task<IActionResult> UpdateCost(int projectId, int costId, UpdateCostDto updateDto)
        {
            var cost = await _context.Costs.FirstOrDefaultAsync(c => c.Id == costId && c.ProjectId == projectId);
            if (cost == null) return NotFound(new { message = "Cost entry not found in this project." });

            if (!await _context.CostCategories.AnyAsync(cc => cc.Id == updateDto.CostCategoryId))
                return BadRequest(new { message = "Cost category not found." });

            cost.CostCategoryId = updateDto.CostCategoryId;
            cost.Amount = updateDto.Amount;
            cost.IncurredDate = DateOnly.FromDateTime(updateDto.IncurredDate);
            cost.Description = updateDto.Description;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{costId}")]
        public async Task<IActionResult> DeleteCost(int projectId, int costId)
        {
            var cost = await _context.Costs.FirstOrDefaultAsync(c => c.Id == costId && c.ProjectId == projectId);
            if (cost == null) return NotFound(new { message = "Cost entry not found." });

            _context.Costs.Remove(cost);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
