using System;
using System.Collections.Generic;

namespace QuanLyDuAn.API.Models;

public partial class ProjectMember
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    public int UserId { get; set; }

    public int ProjectRoleId { get; set; }

    public DateOnly JoinDate { get; set; }

    public DateOnly? LeaveDate { get; set; }

    public bool? IsActive { get; set; }

    public virtual Project Project { get; set; } = null!;

    public virtual ProjectRole ProjectRole { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
