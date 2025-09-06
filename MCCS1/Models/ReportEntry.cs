using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class ReportEntry
{
    public int Id { get; set; }

    public int AdminId { get; set; }

    public string AdminName { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Admin Admin { get; set; } = null!;
}
