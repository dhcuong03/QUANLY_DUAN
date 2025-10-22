using System;
using System.Collections.Generic;

namespace QuanLyDuAn.API.Models;

public partial class ProjectCodeRule
{
    public int Id { get; set; }

    public string ElementType { get; set; } = null!;

    public string? ElementKey { get; set; }

    public string ElementValue { get; set; } = null!;

    public int SortOrder { get; set; }
}
