using System;
using System.Collections.Generic;

namespace QuanLyDuAn.API.Models;

public partial class Milestone
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int? ProgressPercentage { get; set; }

    public virtual Project Project { get; set; } = null!;

    public virtual ICollection<TaskDb> TaskDbs { get; set; } = new List<TaskDb>();
}
