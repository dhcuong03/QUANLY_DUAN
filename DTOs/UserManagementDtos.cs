namespace QuanLyDuAn.API.DTOs.User
{
    // DTO để hiển thị thông tin người dùng ra bên ngoài
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? DepartmentName { get; set; }
        public string? RoleName { get; set; }
        public bool IsActive { get; set; }
    }

    // DTO cho request cập nhật vai trò người dùng
    public class UpdateUserRoleDto
    {
        public int RoleId { get; set; }
    }

    // DTO cho request cập nhật trạng thái người dùng
    public class UpdateUserStatusDto
    {
        public bool IsActive { get; set; }
    }

    // DTO cho request gán người dùng vào phòng ban
    public class AssignDepartmentDto
    {
        public int? DepartmentId { get; set; }
    }
}

namespace QuanLyDuAn.API.DTOs.Role
{
    // DTO để hiển thị thông tin vai trò
    public class RoleDto
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = null!;
    }
}

