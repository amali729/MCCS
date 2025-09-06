using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Advice
{
    public int AdvicesId { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public string? Images { get; set; }

    public DateOnly Date { get; set; }

    public int DoctorId { get; set; }

    public int Category { get; set; }

    public int? Rating { get; set; }

    public virtual Doctor Doctor { get; set; } = null!;
}
