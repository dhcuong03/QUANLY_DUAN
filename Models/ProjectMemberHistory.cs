using System;
using System.Collections.Generic;

namespace QuanLyDuAn.API.Models;

public partial class ProjectMemberHistory
{
    public int Id { get; set; }

    public int? ProjectId { get; set; }

    public int? UserId { get; set; }

    public string Action { get; set; } = null!;

    public string? Details { get; set; }

    public int? ChangedByUserId { get; set; }

    public DateTime? ChangedAt { get; set; }

    public virtual User? ChangedByUser { get; set; }

    public virtual Project? Project { get; set; }

    public virtual User? User { get; set; }
}
