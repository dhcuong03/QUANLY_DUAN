using System;
using System.Collections.Generic;

namespace QuanLyDuAn.API.Models;

public partial class Customer
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? CustomerType { get; set; }

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
}
