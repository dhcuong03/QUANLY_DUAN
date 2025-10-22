namespace QuanLyDuAn.API.DTOs.Profile
{
    // DTO để hiển thị thông tin người dùng
    public class UserProfileDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? AvatarUrl { get; set; }
        public string? DepartmentName { get; set; }
    }

    // DTO để cập nhật thông tin cá nhân
    public class UpdateProfileDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? AvatarUrl { get; set; }
    }

    // DTO để thay đổi mật khẩu
    public class ChangePasswordDto
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
