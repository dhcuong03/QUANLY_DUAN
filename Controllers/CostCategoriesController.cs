using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDuAn.API.DTOs.Cost;
using QuanLyDuAn.API.Models;

namespace QuanLyDuAn.API.Controllers
{
    [Route("api/cost-categories")]
    [ApiController]
    [Authorize(Roles = "Admin,Project Manager")] // Chỉ Admin có quyền quản lý hạng mục chi phí
    public class CostCategoriesController : ControllerBase
    {
        private readonly QuanLyDuAnDbContext _context;

        public CostCategoriesController(QuanLyDuAnDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous] // Cho phép mọi người xem danh sách hạng mục
        public async Task<ActionResult<IEnumerable<CostCategoryDto>>> GetCostCategories()
        {
            return await _context.CostCategories
                .Select(c => new CostCategoryDto { Id = c.Id, Name = c.Name })
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<CostCategoryDto>> CreateCostCategory(CreateCostCategoryDto createDto)
        {
            if (await _context.CostCategories.AnyAsync(c => c.Name == createDto.Name))
            {
                return BadRequest(new { message = "Cost category with this name already exists." });
            }

            var newCategory = new CostCategory { Name = createDto.Name };
            _context.CostCategories.Add(newCategory);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCostCategories), new { id = newCategory.Id }, new CostCategoryDto { Id = newCategory.Id, Name = newCategory.Name });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCostCategory(int id, CreateCostCategoryDto updateDto)
        {
            var category = await _context.CostCategories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            category.Name = updateDto.Name;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCostCategory(int id)
        {
            var category = await _context.CostCategories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            _context.CostCategories.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
