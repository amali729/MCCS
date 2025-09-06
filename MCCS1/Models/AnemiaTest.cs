using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class AnemiaTest
{
    public int AnemiaTestId { get; set; }

    public int MotherId { get; set; }

    public DateTime TestDate { get; set; }

    public decimal HemoglobinLevel { get; set; }

    public string? ResultStatus { get; set; }

    public string? Recommendation { get; set; }

    public virtual Mother Mother { get; set; } = null!;
}
