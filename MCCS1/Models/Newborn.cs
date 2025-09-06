using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Newborn
{
    public int NewbornsId { get; set; }

    public int NumberOfBirths { get; set; }

    public int AgeAtBirth { get; set; }

    public double Weights { get; set; }

    public double Height { get; set; }

    public string BirthResult { get; set; } = null!;

    public string? Nutrition { get; set; }

    public int BirthId { get; set; }

    public virtual Birth Birth { get; set; } = null!;

    public virtual ICollection<Intervention> Interventions { get; set; } = new List<Intervention>();
}
