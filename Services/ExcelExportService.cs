using OfficeOpenXml;
using OfficeOpenXml.Style;
using QuanLyDuAn.API.Models;
using System.Drawing;

namespace QuanLyDuAn.API.Services
{
    public class ExcelExportService
    {
        public byte[] ExportProjectDetailsToExcel(Project project)
        {
            // Thiết lập LicenseContext, bắt buộc cho EPPlus từ phiên bản 5 trở đi
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Project Details");

                // --- Header ---
                worksheet.Cells["A1:D1"].Merge = true;
                worksheet.Cells["A1"].Value = $"Báo cáo chi tiết dự án: {project.Name}";
                worksheet.Cells["A1"].Style.Font.Bold = true;
                worksheet.Cells["A1"].Style.Font.Size = 16;
                worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                // --- Thông tin chung ---
                worksheet.Cells["A3"].Value = "Mã dự án:";
                worksheet.Cells["B3"].Value = project.ProjectCode;
                worksheet.Cells["A4"].Value = "Trạng thái:";
                worksheet.Cells["B4"].Value = project.Status;
                worksheet.Cells["C3"].Value = "Ngày bắt đầu:";
                worksheet.Cells["D3"].Value = project.StartDate.ToString("dd/MM/yyyy");
                worksheet.Cells["C4"].Value = "Ngày kết thúc:";
                worksheet.Cells["D4"].Value = project.EndDate.ToString("dd/MM/yyyy");
                worksheet.Cells["A3:D4"].Style.Font.Bold = true;

                // --- Bảng Milestones ---
                worksheet.Cells["A6"].Value = "DANH SÁCH GIAI ĐOẠN (MILESTONES)";
                worksheet.Cells["A6:D6"].Merge = true;
                worksheet.Cells["A6"].Style.Font.Bold = true;
                worksheet.Cells["A7"].Value = "Tên Giai đoạn";
                worksheet.Cells["B7"].Value = "Ngày bắt đầu";
                worksheet.Cells["C7"].Value = "Ngày kết thúc";
                worksheet.Cells["D7"].Value = "Tiến độ (%)";
                worksheet.Cells["A7:D7"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells["A7:D7"].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

                int milestoneRow = 8;
                foreach (var milestone in project.Milestones)
                {
                    worksheet.Cells[milestoneRow, 1].Value = milestone.Name;
                    worksheet.Cells[milestoneRow, 2].Value = milestone.StartDate?.ToString("dd/MM/yyyy");
                    worksheet.Cells[milestoneRow, 3].Value = milestone.EndDate?.ToString("dd/MM/yyyy");
                    worksheet.Cells[milestoneRow, 4].Value = milestone.ProgressPercentage;
                    milestoneRow++;
                }

                // --- Bảng Tasks ---
                int taskHeaderRow = milestoneRow + 1;
                worksheet.Cells[taskHeaderRow, 1].Value = "DANH SÁCH CÔNG VIỆC (TASKS)";
                worksheet.Cells[taskHeaderRow, 1, taskHeaderRow, 5].Merge = true;
                worksheet.Cells[taskHeaderRow, 1].Style.Font.Bold = true;

                int taskDataHeaderRow = taskHeaderRow + 1;
                worksheet.Cells[taskDataHeaderRow, 1].Value = "Tiêu đề";
                worksheet.Cells[taskDataHeaderRow, 2].Value = "Người thực hiện";
                worksheet.Cells[taskDataHeaderRow, 3].Value = "Hạn chót";
                worksheet.Cells[taskDataHeaderRow, 4].Value = "Trạng thái";
                worksheet.Cells[taskDataHeaderRow, 5].Value = "Mức ưu tiên";
                worksheet.Cells[taskDataHeaderRow, 1, taskDataHeaderRow, 5].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[taskDataHeaderRow, 1, taskDataHeaderRow, 5].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

                int taskRow = taskDataHeaderRow + 1;
                foreach (var task in project.TaskDbs)
                {
                    worksheet.Cells[taskRow, 1].Value = task.Title;
                    worksheet.Cells[taskRow, 2].Value = task.Assignee?.FullName ?? "N/A";
                    worksheet.Cells[taskRow, 3].Value = task.DueDate?.ToString("dd/MM/yyyy");
                    worksheet.Cells[taskRow, 4].Value = task.Status;
                    worksheet.Cells[taskRow, 5].Value = task.Priority;
                    taskRow++;
                }

                // Tự động căn chỉnh cột
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                return package.GetAsByteArray();
            }
        }
    }
}

