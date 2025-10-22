using System;
using System.Collections.Generic;

namespace QuanLyDuAn.API.Models;

public partial class Cost
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    public int CostCategoryId { get; set; }

    public decimal Amount { get; set; }

    public DateOnly IncurredDate { get; set; }

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual CostCategory CostCategory { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;
}
