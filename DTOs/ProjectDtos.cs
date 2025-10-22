using System.ComponentModel.DataAnnotations;

namespace QuanLyDuAn.API.DTOs.Project
{
    // DTO để hiển thị thông tin chi tiết của dự án
    public class ProjectDetailDto
    {
        public int Id { get; set; }
        public string ProjectCode { get; set; }
        public string Name { get; set; }
        public string CustomerName { get; set; }
        public string ProjectTypeName { get; set; }
        public string Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public decimal Budget { get; set; }
        public int ProgressPercentage { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // DTO cho việc tạo mới một dự án
    public class CreateProjectDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int ProjectTypeId { get; set; }

        public string? ProjectCode { get; set; } // Null nếu muốn sinh tự động

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public decimal Budget { get; set; } = 0;
        public string? Description { get; set; }
    }

    // DTO để cập nhật thông tin dự án
    public class UpdateProjectDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public int CustomerId { get; set; }
        [Required]
        public int ProjectTypeId { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        public decimal Budget { get; set; }
        public string? Description { get; set; }
    }

    // DTO để cập nhật trạng thái dự án
    public class UpdateProjectStatusDto
    {
        [Required]
        public string Status { get; set; }
    }
}
