namespace QuanLyDuAn.API.DTOs.Report
{
    // DTO cho dashboard tổng quan
    public class DashboardSummaryDto
    {
        public int TotalProjects { get; set; }
        public int ActiveProjects { get; set; }
        public int CompletedProjects { get; set; }
        public int TotalUsers { get; set; }
        public int ProjectsOverBudget { get; set; }
        public decimal TotalBudgetOfAllProjects { get; set; }
        public decimal TotalCostOfAllProjects { get; set; }
    }

    // DTO cho biểu đồ phân phối trạng thái dự án
    public class ProjectStatusCountDto
    {
        public string Status { get; set; } = null!;
        public int Count { get; set; }
    }

    // DTO cho biểu đồ phân phối trạng thái công việc của một dự án
    public class TaskStatusCountDto
    {
        public string Status { get; set; } = null!;
        public int Count { get; set; }
    }

    // DTO cho biểu đồ chi phí theo thời gian của một dự án
    public class CostOverTimeDataPointDto
    {
        public DateTime Date { get; set; }
        public decimal CumulativeCost { get; set; }
    }

    // --- CÁC DTO MỚI CHO CHỨC NĂNG THỐNG KÊ NÂNG CAO ---

    // DTO for project distribution by customer
    public class ProjectCountByCustomerDto
    {
        public string CustomerName { get; set; } = null!;
        public int ProjectCount { get; set; }
    }

    // DTO for project distribution by type
    public class ProjectCountByTypeDto
    {
        public string ProjectTypeName { get; set; } = null!;
        public int ProjectCount { get; set; }
    }

    // DTO for cost statistics by department
    public class CostByDepartmentDto
    {
        public string DepartmentName { get; set; } = null!;
        public decimal TotalCost { get; set; }
    }

    // DTO for project performance comparison
    public class ProjectPerformanceDto
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = null!;
        public decimal Budget { get; set; }
        public decimal TotalCost { get; set; }
        public int ProgressPercentage { get; set; }
        // Sửa lỗi: Đổi tên và kiểu dữ liệu để khớp với Controller
        public double CostPerformanceIndex { get; set; }
    }

    // DTO for personnel KPI
    public class UserKpiDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public int ActiveProjectsCount { get; set; }
        public int TotalTasksAssigned { get; set; }
        public int CompletedTasksCount { get; set; }
        public double CompletionRate { get; set; }
    }
}

