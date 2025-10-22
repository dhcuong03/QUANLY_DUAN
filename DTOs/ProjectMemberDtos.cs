// DTOs for Project Member Management
namespace QuanLyDuAn.API.DTOs.ProjectMember
{
    /// <summary>
    /// DTO để thêm một thành viên mới vào dự án.
    /// </summary>
    public class AddProjectMemberDto
    {
        public int UserId { get; set; }
        public int ProjectRoleId { get; set; }
        public DateTime JoinDate { get; set; }
    }

    /// <summary>
    /// DTO để hiển thị thông tin chi tiết của một thành viên trong dự án.
    /// </summary>
    public class ProjectMemberDetailDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string RoleName { get; set; }
        public DateTime JoinDate { get; set; }
        public DateTime? LeaveDate { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// DTO để hiển thị lịch sử thay đổi nhân sự.
    /// </summary>
    public class ProjectMemberHistoryDto
    {
        public string UserName { get; set; }
        public string Action { get; set; } // "Added", "Removed"
        public string Details { get; set; }
        public string ChangedByUserName { get; set; }
        public DateTime ChangedAt { get; set; }
    }
}
