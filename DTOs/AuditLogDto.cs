namespace QuanLyDuAn.API.DTOs.AuditLog
{
    public class AuditLogDto
    {
        public long Id { get; set; }
        public string? UserName { get; set; }
        public string ActionType { get; set; } = null!;
        public string? TargetId { get; set; }
        public string? Details { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
