using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDuAn.API.DTOs.SystemSetting;
using QuanLyDuAn.API.Models;

namespace QuanLyDuAn.API.Controllers
{
    [Route("api/system-settings")]
    [ApiController]
    [Authorize(Roles = "Admin")] // Chỉ Admin có quyền truy cập
    public class SystemSettingsController : ControllerBase
    {
        private readonly QuanLyDuAnDbContext _context;

        public SystemSettingsController(QuanLyDuAnDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy tất cả cấu hình hệ thống.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SystemSettingDto>>> GetSystemSettings()
        {
            var settings = await _context.SystemSettings
                .Select(s => new SystemSettingDto { Key = s.Key, Value = s.Value })
                .ToListAsync();
            return Ok(settings);
        }

        /// <summary>
        /// Cập nhật hoặc tạo mới một cấu hình hệ thống.
        /// </summary>
        [HttpPut("{key}")]
        public async Task<IActionResult> UpsertSystemSetting(string key, [FromBody] UpdateSystemSettingDto updateDto)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return BadRequest("Key cannot be empty.");
            }

            var setting = await _context.SystemSettings.FirstOrDefaultAsync(s => s.Key == key);

            if (setting == null)
            {
                // Nếu chưa có thì tạo mới
                setting = new SystemSetting
                {
                    Key = key,
                    Value = updateDto.Value
                };
                _context.SystemSettings.Add(setting);
            }
            else
            {
                // Nếu đã có thì cập nhật
                setting.Value = updateDto.Value;
                _context.Entry(setting).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
