using System;
using System.Collections.Generic;

namespace QuanLyDuAn.API.Models;

public partial class ProjectRole
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();
}
