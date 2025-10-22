namespace QuanLyDuAn.API.DTOs.Cost
{
    // DTO for creating/updating a cost category
    public class CostCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class CreateCostCategoryDto
    {
        public string Name { get; set; }
    }

    // DTO for creating/updating a cost entry
    public class CreateCostDto
    {
        public int CostCategoryId { get; set; }
        public decimal Amount { get; set; }
        public DateTime IncurredDate { get; set; }
        public string? Description { get; set; }
    }

    public class UpdateCostDto : CreateCostDto { }

    // DTO for displaying cost details
    public class CostDetailDto
    {
        public int Id { get; set; }
        public string CostCategoryName { get; set; }
        public decimal Amount { get; set; }
        public DateTime IncurredDate { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // DTO for project cost summary
    public class ProjectCostSummaryDto
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public decimal Budget { get; set; }
        public decimal TotalCost { get; set; }
        public decimal RemainingBudget { get; set; }
        public bool IsOverBudget { get; set; }
        public decimal OverBudgetAmount { get; set; }
        public string WarningMessage { get; set; }
    }
}
