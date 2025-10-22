using System;
using System.Collections.Generic;

namespace QuanLyDuAn.API.Models;

public partial class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? AvatarUrl { get; set; }

    public int? DepartmentId { get; set; }

    public int? RoleId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual Department? Department { get; set; }

    public virtual ICollection<ProjectMemberHistory> ProjectMemberHistoryChangedByUsers { get; set; } = new List<ProjectMemberHistory>();

    public virtual ICollection<ProjectMemberHistory> ProjectMemberHistoryUsers { get; set; } = new List<ProjectMemberHistory>();

    public virtual ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();

    public virtual Role? Role { get; set; }

    public virtual ICollection<TaskDb> TaskDbs { get; set; } = new List<TaskDb>();
}
