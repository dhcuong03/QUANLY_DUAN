namespace QuanLyDuAn.API.DTOs.Department
{
    // DTO để hiển thị thông tin chi tiết của một phòng ban
    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int MemberCount { get; set; }
    }

    // DTO dùng cho việc tạo mới hoặc cập nhật một phòng ban
    public class CreateUpdateDepartmentDto
    {
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
