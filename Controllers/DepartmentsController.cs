using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDuAn.API.DTOs.Department;
using QuanLyDuAn.API.Models;

namespace QuanLyDuAn.API.Controllers
{
    [Route("api/departments")]
    [ApiController]
    [Authorize(Roles = "Admin")] // Chỉ Admin có quyền quản lý phòng ban
    public class DepartmentsController : ControllerBase
    {
        private readonly QuanLyDuAnDbContext _context;

        public DepartmentsController(QuanLyDuAnDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy danh sách tất cả các phòng ban.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetDepartments()
        {
            var departments = await _context.Departments
                .Select(d => new DepartmentDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Description = d.Description,
                    MemberCount = d.Users.Count() // Đếm số lượng thành viên
                })
                .ToListAsync();
            return Ok(departments);
        }

        /// <summary>
        /// Tạo một phòng ban mới.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<DepartmentDto>> CreateDepartment(CreateUpdateDepartmentDto createDto)
        {
            var department = new Department
            {
                Name = createDto.Name,
                Description = createDto.Description
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            var departmentDto = new DepartmentDto { Id = department.Id, Name = department.Name, Description = department.Description, MemberCount = 0 };

            return CreatedAtAction(nameof(GetDepartments), new { id = department.Id }, departmentDto);
        }

        /// <summary>
        /// Cập nhật thông tin một phòng ban.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartment(int id, CreateUpdateDepartmentDto updateDto)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound();
            }

            department.Name = updateDto.Name;
            department.Description = updateDto.Description;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Xóa một phòng ban.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound();
            }

            // Do ràng buộc ON DELETE SET NULL, các user thuộc phòng ban này sẽ có department_id = NULL
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
