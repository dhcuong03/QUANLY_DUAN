using System;
using System.Collections.Generic;

namespace QuanLyDuAn.API.Models;

public partial class Project
{
    public int Id { get; set; }

    public string ProjectCode { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int? CustomerId { get; set; }

    public int? ProjectTypeId { get; set; }

    public string Status { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public DateOnly? ActualEndDate { get; set; }

    public decimal? Budget { get; set; }

    public int? ProgressPercentage { get; set; }

    public string? Description { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Cost> Costs { get; set; } = new List<Cost>();

    public virtual Customer? Customer { get; set; }

    public virtual ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();

    public virtual ICollection<ProjectMemberHistory> ProjectMemberHistories { get; set; } = new List<ProjectMemberHistory>();

    public virtual ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();

    public virtual ProjectType? ProjectType { get; set; }

    public virtual ICollection<TaskDb> TaskDbs { get; set; } = new List<TaskDb>();
}
