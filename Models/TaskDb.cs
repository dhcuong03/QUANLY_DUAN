using System;
using System.Collections.Generic;

namespace QuanLyDuAn.API.Models;

public partial class TaskDb
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    public int? MilestoneId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string Status { get; set; } = null!;

    public int? AssigneeId { get; set; }

    public DateOnly? DueDate { get; set; }

    public int? Priority { get; set; }

    public int? ParentTaskId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User? Assignee { get; set; }

    public virtual ICollection<TaskDb> InverseParentTask { get; set; } = new List<TaskDb>();

    public virtual Milestone? Milestone { get; set; }

    public virtual TaskDb? ParentTask { get; set; }

    public virtual Project Project { get; set; } = null!;
}
