namespace QuanLyDuAn.API.DTOs.ProjectCodeRule
{
    // DTO để hiển thị thông tin quy tắc
    public class ProjectCodeRuleDto
    {
        public int Id { get; set; }
        public string ElementType { get; set; } = null!;
        public string? ElementKey { get; set; }
        public string ElementValue { get; set; } = null!;
        public int SortOrder { get; set; }
    }

    // DTO để tạo mới quy tắc
    public class CreateProjectCodeRuleDto
    {
        public string ElementType { get; set; } = null!;
        public string? ElementKey { get; set; }
        public string ElementValue { get; set; } = null!;
        public int SortOrder { get; set; }
    }
}
