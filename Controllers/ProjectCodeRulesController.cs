using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDuAn.API.DTOs.ProjectCodeRule;
using QuanLyDuAn.API.Models;

namespace QuanLyDuAn.API.Controllers
{
    [Route("api/project-code-rules")]
    [ApiController]
    [Authorize(Roles = "Admin")] // Chỉ Admin có quyền quản lý quy tắc
    public class ProjectCodeRulesController : ControllerBase
    {
        private readonly QuanLyDuAnDbContext _context;

        public ProjectCodeRulesController(QuanLyDuAnDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy danh sách tất cả các quy tắc sinh mã dự án.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectCodeRuleDto>>> GetProjectCodeRules()
        {
            var rules = await _context.ProjectCodeRules
                .OrderBy(r => r.SortOrder)
                .Select(r => new ProjectCodeRuleDto
                {
                    Id = r.Id,
                    ElementType = r.ElementType,
                    ElementKey = r.ElementKey,
                    ElementValue = r.ElementValue,
                    SortOrder = r.SortOrder
                })
                .ToListAsync();
            return Ok(rules);
        }

        /// <summary>
        /// Tạo một quy tắc mới.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ProjectCodeRuleDto>> CreateProjectCodeRule(CreateProjectCodeRuleDto createDto)
        {
            var newRule = new ProjectCodeRule
            {
                ElementType = createDto.ElementType,
                ElementKey = createDto.ElementKey,
                ElementValue = createDto.ElementValue,
                SortOrder = createDto.SortOrder
            };

            _context.ProjectCodeRules.Add(newRule);
            await _context.SaveChangesAsync();

            var resultDto = new ProjectCodeRuleDto
            {
                Id = newRule.Id,
                ElementType = newRule.ElementType,
                ElementKey = newRule.ElementKey,
                ElementValue = newRule.ElementValue,
                SortOrder = newRule.SortOrder
            };

            return CreatedAtAction(nameof(GetProjectCodeRules), new { id = newRule.Id }, resultDto);
        }

        /// <summary>
        /// Xóa một quy tắc.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProjectCodeRule(int id)
        {
            var rule = await _context.ProjectCodeRules.FindAsync(id);
            if (rule == null)
            {
                return NotFound();
            }

            _context.ProjectCodeRules.Remove(rule);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
