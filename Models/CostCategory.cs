using System;
using System.Collections.Generic;

namespace QuanLyDuAn.API.Models;

public partial class CostCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Cost> Costs { get; set; } = new List<Cost>();
}
