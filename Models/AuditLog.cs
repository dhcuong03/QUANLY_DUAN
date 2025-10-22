using System;
using System.Collections.Generic;

namespace QuanLyDuAn.API.Models;

public partial class AuditLog
{
    public long Id { get; set; }

    public int? UserId { get; set; }

    public string ActionType { get; set; } = null!;

    public string? TargetId { get; set; }

    public string? Details { get; set; }

    public string? IpAddress { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User? User { get; set; }
}
