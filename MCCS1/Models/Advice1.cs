using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Advice1
{
    public int AdvicesId { get; set; }

    public string Content { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Images { get; set; }

    public DateTime Date { get; set; }

    public int DoctorId { get; set; }

    public virtual Doctor Doctor { get; set; } = null!;
}
