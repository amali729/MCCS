using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class PrenatalVisit
{
    public int PrenatalVisitsId { get; set; }

    public DateOnly CurrentDates { get; set; }

    public int PreviousVisits { get; set; }

    public double? Muac { get; set; }

    public double? Hemoglobin { get; set; }

    public int? Tetanus { get; set; }

    public int? PregnancyDurationWeeks { get; set; }

    public bool? HighBloodPressure { get; set; }

    public int PrenatalId { get; set; }

    public string? Nots { get; set; }

    public virtual ICollection<Complication> Complications { get; set; } = new List<Complication>();

    public virtual Prenatal Prenatal { get; set; } = null!;

    public virtual ICollection<Complication> ComplicationsNavigation { get; set; } = new List<Complication>();
}
