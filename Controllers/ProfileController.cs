using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDuAn.API.DTOs.Profile;
using QuanLyDuAn.API.Models;
using System.Security.Claims;

namespace QuanLyDuAn.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Yêu cầu tất cả các action trong controller này phải được xác thực
    public class ProfileController : ControllerBase
    {
        private readonly QuanLyDuAnDbContext _context;

        public ProfileController(QuanLyDuAnDbContext context)
        {
            _context = context;
        }

        // Lấy User Id từ token của người dùng đang đăng nhập
        private int GetCurrentUserId()
        {
            // Lấy claim có type là "userId" mà chúng ta đã định nghĩa trong AuthController
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }
            // Trường hợp không tìm thấy hoặc không parse được, trả về -1 hoặc throw exception
            return -1;
        }

        // GET: api/profile
        [HttpGet]
        public async Task<ActionResult<UserProfileDto>> GetProfile()
        {
            var userId = GetCurrentUserId();
            if (userId == -1)
            {
                return Unauthorized();
            }

            var user = await _context.Users
                .Include(u => u.Department) // Join với bảng Department để lấy tên phòng ban
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            var userProfile = new UserProfileDto
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                AvatarUrl = user.AvatarUrl,
                DepartmentName = user.Department?.Name // Lấy tên phòng ban nếu có
            };

            return Ok(userProfile);
        }

        // PUT: api/profile
        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto updateProfileDto)
        {
            var userId = GetCurrentUserId();
            if (userId == -1)
            {
                return Unauthorized();
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            // Kiểm tra xem email mới có bị trùng với người dùng khác không
            if (await _context.Users.AnyAsync(u => u.Email == updateProfileDto.Email && u.Id != userId))
            {
                return BadRequest(new { message = "Email already in use by another account." });
            }

            user.FullName = updateProfileDto.FullName;
            user.Email = updateProfileDto.Email;
            user.AvatarUrl = updateProfileDto.AvatarUrl;
            // Cột updated_at sẽ tự động cập nhật bởi trigger trong DB

            _context.Entry(user).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Profile updated successfully." });
        }

        // PUT: api/profile/change-password
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
        {
            var userId = GetCurrentUserId();
            if (userId == -1)
            {
                return Unauthorized();
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            // Xác thực mật khẩu hiện tại
            if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.CurrentPassword, user.PasswordHash))
            {
                return BadRequest(new { message = "Incorrect current password." });
            }

            // Hash mật khẩu mới và cập nhật
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);

            _context.Entry(user).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Password changed successfully." });
        }
    }
}
