namespace QuanLyDuAn.API.DTOs.SystemSetting
{
    public class SystemSettingDto
    {
        public string Key { get; set; } = null!;
        public string Value { get; set; } = null!;
    }

    public class UpdateSystemSettingDto
    {
        public string Value { get; set; } = null!;
    }
}
    