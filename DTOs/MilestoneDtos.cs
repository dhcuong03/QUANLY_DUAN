namespace QuanLyDuAn.API.DTOs.Milestone
{
    // DTO để tạo một milestone mới
    public class CreateMilestoneDto
    {
        public string Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    // DTO để cập nhật một milestone
    public class UpdateMilestoneDto
    {
        public string Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int ProgressPercentage { get; set; }
    }

    // DTO để hiển thị thông tin chi tiết milestone
    public class MilestoneDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int ProgressPercentage { get; set; }
    }
}

