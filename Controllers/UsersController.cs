using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDuAn.API.DTOs.Role;
using QuanLyDuAn.API.DTOs.User;
using QuanLyDuAn.API.Models;

namespace QuanLyDuAn.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")] // Chỉ người dùng có vai trò "Admin" mới có thể truy cập
    public class UsersController : ControllerBase
    {
        private readonly QuanLyDuAnDbContext _context;

        public UsersController(QuanLyDuAnDbContext context)
        {
            _context = context;
        }

        // GET: api/users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
        {
            var users = await _context.Users
                .Include(u => u.Department)
                .Include(u => u.Role)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    FullName = u.FullName,
                    Email = u.Email,
                    DepartmentName = u.Department != null ? u.Department.Name : "N/A",
                    RoleName = u.Role != null ? u.Role.RoleName : "N/A",
                    IsActive = u.IsActive ?? false
                })
                .ToListAsync();

            return Ok(users);
        }

        // GET: api/users/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.Department)
                .Include(u => u.Role)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    FullName = u.FullName,
                    Email = u.Email,
                    DepartmentName = u.Department != null ? u.Department.Name : "N/A",
                    RoleName = u.Role != null ? u.Role.RoleName : "N/A",
                    IsActive = u.IsActive ?? false
                })
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        // PUT: api/users/{id}/role
        [HttpPut("{id}/role")]
        public async Task<IActionResult> UpdateUserRole(int id, [FromBody] UpdateUserRoleDto updateUserRoleDto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            var roleExists = await _context.Roles.AnyAsync(r => r.Id == updateUserRoleDto.RoleId);
            if (!roleExists)
            {
                return BadRequest(new { message = "Invalid Role ID." });
            }

            user.RoleId = updateUserRoleDto.RoleId;
            await _context.SaveChangesAsync();

            return Ok(new { message = "User role updated successfully." });
        }

        // PUT: api/users/{id}/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateUserStatus(int id, [FromBody] UpdateUserStatusDto updateUserStatusDto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            user.IsActive = updateUserStatusDto.IsActive;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"User has been {(user.IsActive == true ? "activated" : "deactivated")}." });
        }

        /// <summary>
        /// Gán một người dùng vào một phòng ban.
        /// </summary>
        [HttpPut("{id}/assign-department")]
        public async Task<IActionResult> AssignUserToDepartment(int id, [FromBody] AssignDepartmentDto assignDto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            // Kiểm tra xem phòng ban có tồn tại không, nếu departmentId không phải là null
            if (assignDto.DepartmentId.HasValue && !await _context.Departments.AnyAsync(d => d.Id == assignDto.DepartmentId.Value))
            {
                return BadRequest(new { message = "Department not found." });
            }

            user.DepartmentId = assignDto.DepartmentId;
            await _context.SaveChangesAsync();

            return Ok(new { message = "User's department updated successfully." });
        }


        // GET: api/users/roles
        [HttpGet("roles")]
        public async Task<ActionResult<IEnumerable<RoleDto>>> GetRoles()
        {
            return await _context.Roles
                .Select(r => new RoleDto { Id = r.Id, RoleName = r.RoleName })
                .ToListAsync();
        }
    }
}

