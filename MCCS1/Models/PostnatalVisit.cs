using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class PostnatalVisit
{
    public int PostnatalVisitsId { get; set; }

    public int PreviousVisits { get; set; }

    public DateOnly CurrentDates { get; set; }

    public double? Muac { get; set; }

    public double? Hemoglobin { get; set; }

    public int BirthId { get; set; }

    public string? ComplicationNotes { get; set; }

    public string? IntervetionNotes { get; set; }

    public virtual Birth Birth { get; set; } = null!;

    public virtual ICollection<Complication> Complications { get; set; } = new List<Complication>();

    public virtual ICollection<Intervention> Interventions { get; set; } = new List<Intervention>();
}
